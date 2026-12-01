using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using RutaEuropa.Services;

namespace RutaEuropa.Models.ViewModels
{
    // Formulario de la calculadora + resultado.
    // Del formulario solo llegan IDs y semanas: los PRECIOS siempre se leen de la BD,
    // nunca del navegador (si no, alguien podría mandar un precio falso).
    public class BudgetViewModel
    {
        [Required(ErrorMessage = "Elige un curso.")]
        [Display(Name = "Curso")]
        public int? CourseId { get; set; }

        [Required(ErrorMessage = "Indica las semanas.")]
        [Range(1, 52, ErrorMessage = "Las semanas deben estar entre 1 y 52.")]
        [Display(Name = "Semanas")]
        public int? Weeks { get; set; }

        // Casillas marcadas (servicios de la agencia y costos opcionales).
        public List<int> SelectedServiceIds { get; set; } = new();
        public List<int> SelectedCostItemIds { get; set; } = new();

        // ---- Datos para pintar el formulario (los llena el controlador) ----
        [ValidateNever] public SelectList? Courses { get; set; }
        [ValidateNever] public List<AgencyService> Services { get; set; } = new();
        [ValidateNever] public List<CostItem> MandatoryCostItems { get; set; } = new();
        [ValidateNever] public List<CostItem> OptionalCostItems { get; set; } = new();

        // ---- Resultado (null hasta que se pulsa "Calcular") ----
        [ValidateNever] public BudgetResult? Result { get; set; }

        // Tipo de cambio EUR→BOB (solo si el Admin lo cargó en AppSettings).
        [ValidateNever] public decimal? EurToBobRate { get; set; }
    }
}
