using RutaEuropa.Models;

namespace RutaEuropa.Services
{
    // Calcula qué porcentaje del perfil está completo.
    // Cuenta 7 datos que sirven para personalizar el viaje. Las casillas (sí/no)
    // y las notas no cuentan, porque "no" también es una respuesta válida.
    public static class ProfileCompletion
    {
        private const int TotalFields = 7;

        public static int Calculate(StudentProfile? profile)
        {
            if (profile == null) return 0;

            int filled = 0;
            if (!string.IsNullOrWhiteSpace(profile.Phone)) filled++;
            if (profile.BirthDate.HasValue) filled++;
            if (!string.IsNullOrWhiteSpace(profile.CityOfResidence)) filled++;
            if (!string.IsNullOrWhiteSpace(profile.Occupation)) filled++;
            if (profile.DesiredStartDate.HasValue) filled++;
            if (profile.CourseWeeks.HasValue) filled++;
            if (profile.PreferredCourseId.HasValue) filled++;

            // Redondeo hacia abajo: 100% solo cuando están los 7 datos.
            return filled * 100 / TotalFields;
        }
    }
}
