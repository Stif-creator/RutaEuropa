// Ruta Europa — JavaScript mínimo (sin frameworks).

// Botón "Marcar como verificado hoy": <button type="button" data-today-target="IdDelInput">.
// Escribe la fecha de HOY (hora local, formato yyyy-MM-dd que usa <input type="date">).
document.addEventListener('click', function (e) {
    const button = e.target.closest('[data-today-target]');
    if (!button) return;

    const input = document.getElementById(button.dataset.todayTarget);
    if (!input) return;

    const now = new Date();
    const pad = n => String(n).padStart(2, '0');
    input.value = `${now.getFullYear()}-${pad(now.getMonth() + 1)}-${pad(now.getDate())}`;
});
