using System.Globalization;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using RutaEuropa.Data;

namespace RutaEuropa.Services
{
    // Resultado del tipo de cambio que se muestra en la calculadora y en el panel.
    public record ExchangeRateInfo(
        decimal EurToBob,      // 1 EUR = X Bs  (lo que usa la calculadora)
        decimal? UsdToBob,     // 1 USD = X Bs  (dólar paralelo)
        decimal? EurToUsd,     // 1 EUR = X USD (Banco Central Europeo)
        string Source,         // de dónde salió el dato
        DateTime UpdatedAt,
        bool IsLive);          // true = consultado en internet; false = manual o último dato guardado

    // Tipo de cambio EN TIEMPO REAL (pedido del equipo, 2-dic).
    //
    // En Bolivia el tipo de cambio "oficial" (~6,96 Bs por dólar) no es el que se consigue en la calle:
    // el mercado real es el "paralelo". La referencia más usada para medirlo es el mercado P2P de
    // Binance (USDT ↔ bolivianos). Por eso:
    //   1 USD → Bs : promedio compra/venta de Binance P2P, vía la API pública de CriptoYa
    //                (si falla, se consulta Binance P2P directamente).
    //   1 EUR → USD: cotización del Banco Central Europeo, vía la API pública de Frankfurter.
    //   1 EUR → Bs = (1 EUR → USD) × (1 USD → Bs).
    //
    // Para no consultar internet en cada página, el resultado se guarda en memoria 10 minutos.
    // Si internet falla, se usa el último dato bueno; si no hay ninguno, el valor manual del Admin.
    // NO se envía ningún dato del usuario a esas webs: solo se piden las cotizaciones.
    public class ExchangeRateService
    {
        public const string ModeKey = "ExchangeRateMode";     // AppSetting: "auto" o "manual"
        public const string ManualRateKey = "EurToBobRate";   // AppSetting: 1 EUR = X Bs (manual)
        public const string ModeAuto = "auto";
        public const string ModeManual = "manual";

        private const string CacheKey = "fx:live";
        private static readonly TimeSpan CacheTime = TimeSpan.FromMinutes(10);

        // Último dato bueno obtenido de internet (sobrevive mientras la app esté encendida).
        private static ExchangeRateInfo? _lastGood;

        private readonly HttpClient _http;
        private readonly IMemoryCache _cache;
        private readonly ILogger<ExchangeRateService> _logger;

        public ExchangeRateService(HttpClient http, IMemoryCache cache, ILogger<ExchangeRateService> logger)
        {
            _http = http;
            _http.Timeout = TimeSpan.FromSeconds(8);
            _cache = cache;
            _logger = logger;
        }

        // Tipo de cambio a usar según el modo que eligió el Admin. null = no hay ningún dato.
        public async Task<ExchangeRateInfo?> GetAsync(AppDbContext context)
        {
            string mode = await GetModeAsync(context);
            var manual = await GetManualAsync(context);

            if (mode == ModeManual)
                return manual;

            var live = await GetLiveAsync();
            if (live != null) return live;

            // Sin internet: último dato bueno (si es de las últimas 24 h) o el manual.
            if (_lastGood != null && _lastGood.UpdatedAt > DateTime.Now.AddHours(-24))
                return _lastGood with { IsLive = false, Source = _lastGood.Source + " (último dato disponible)" };
            return manual;
        }

        public static async Task<string> GetModeAsync(AppDbContext context)
        {
            var value = await context.AppSettings.AsNoTracking()
                .Where(s => s.Key == ModeKey).Select(s => s.Value).FirstOrDefaultAsync();
            return value == ModeManual ? ModeManual : ModeAuto; // por defecto: automático
        }

        public static async Task<ExchangeRateInfo?> GetManualAsync(AppDbContext context)
        {
            var setting = await context.AppSettings.AsNoTracking().FirstOrDefaultAsync(s => s.Key == ManualRateKey);
            if (setting != null
                && decimal.TryParse(setting.Value.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal rate)
                && rate > 0)
            {
                return new ExchangeRateInfo(rate, null, null, "Valor manual del administrador", setting.UpdatedAt, false);
            }
            return null;
        }

        // Consulta en internet (con caché de 10 minutos). null si no se pudo.
        public async Task<ExchangeRateInfo?> GetLiveAsync()
        {
            if (_cache.TryGetValue(CacheKey, out ExchangeRateInfo? cached) && cached != null)
                return cached;

            try
            {
                var (usdToBob, usdSource) = await GetUsdToBobAsync();
                decimal eurToUsd = await GetEurToUsdAsync();

                var info = new ExchangeRateInfo(
                    EurToBob: Math.Round(usdToBob * eurToUsd, 2),
                    UsdToBob: Math.Round(usdToBob, 2),
                    EurToUsd: Math.Round(eurToUsd, 4),
                    Source: $"Dólar paralelo ({usdSource}) × EUR/USD (Banco Central Europeo, vía Frankfurter)",
                    UpdatedAt: DateTime.Now,
                    IsLive: true);

                _cache.Set(CacheKey, info, CacheTime);
                _lastGood = info;
                return info;
            }
            catch (Exception ex)
            {
                // No se rompe la página: se registra y se usa el respaldo.
                _logger.LogWarning(ex, "No se pudo obtener el tipo de cambio en tiempo real.");
                return null;
            }
        }

        // 1 USD → Bs en el mercado paralelo (Binance P2P).
        private async Task<(decimal Rate, string Source)> GetUsdToBobAsync()
        {
            try
            {
                using var doc = JsonDocument.Parse(await _http.GetStringAsync("https://criptoya.com/api/binancep2p/USDT/BOB/1"));
                decimal ask = doc.RootElement.GetProperty("ask").GetDecimal();
                decimal bid = doc.RootElement.GetProperty("bid").GetDecimal();
                decimal mid = (ask + bid) / 2;
                if (IsReasonableBob(mid)) return (mid, "Binance P2P vía CriptoYa");
            }
            catch (Exception ex)
            {
                _logger.LogInformation(ex, "CriptoYa no respondió; se intenta Binance P2P directo.");
            }

            // Respaldo: anuncios de venta de USDT por bolivianos en Binance P2P (se toma la mediana).
            string body = """{"asset":"USDT","fiat":"BOB","tradeType":"SELL","page":1,"rows":10,"payTypes":[],"publisherType":null}""";
            using var response = await _http.PostAsync("https://p2p.binance.com/bapi/c2c/v2/friendly/c2c/adv/search",
                new StringContent(body, Encoding.UTF8, "application/json"));
            response.EnsureSuccessStatusCode();
            using var p2p = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            var prices = p2p.RootElement.GetProperty("data").EnumerateArray()
                .Select(a => decimal.Parse(a.GetProperty("adv").GetProperty("price").GetString()!, CultureInfo.InvariantCulture))
                .OrderBy(p => p)
                .ToList();
            if (prices.Count == 0) throw new InvalidOperationException("Binance P2P no devolvió anuncios.");
            decimal median = prices[prices.Count / 2];
            if (!IsReasonableBob(median)) throw new InvalidOperationException($"Cotización fuera de rango: {median}");
            return (median, "Binance P2P");
        }

        // 1 EUR → USD (Banco Central Europeo).
        private async Task<decimal> GetEurToUsdAsync()
        {
            using var doc = JsonDocument.Parse(await _http.GetStringAsync("https://api.frankfurter.dev/v1/latest?base=EUR&symbols=USD"));
            decimal rate = doc.RootElement.GetProperty("rates").GetProperty("USD").GetDecimal();
            if (rate < 0.5m || rate > 2m) throw new InvalidOperationException($"EUR/USD fuera de rango: {rate}");
            return rate;
        }

        // Control de cordura: si una web devolviera un número absurdo, no se usa.
        private static bool IsReasonableBob(decimal rate) => rate >= 5m && rate <= 60m;
    }
}
