using System;
using System.Collections.Generic;
using System.Linq;

namespace AnalisisAcademico
{
    public class Estadistica
    {
        public double PromedioGrupo(List<double> calificaciones)
        {
            return calificaciones.Average();
        }

        public double Mediana(List<double> calificaciones)
        {
            var ordenadas = calificaciones.OrderBy(c => c).ToList();
            int n = ordenadas.Count;

            if (n % 2 == 0)
                return (ordenadas[n / 2 - 1] + ordenadas[n / 2]) / 2.0;
            else
                return ordenadas[n / 2];
        }

        public double DesviacionEstandar(List<double> calificaciones)
        {
            double promedio = PromedioGrupo(calificaciones);
            double suma = calificaciones.Sum(c => Math.Pow(c - promedio, 2));
            return Math.Sqrt(suma / calificaciones.Count);
        }

        public Dictionary<string, int> Distribucion(List<double> calificaciones)
        {
            return new Dictionary<string, int>()
            {
                {"0-59", calificaciones.Count(x => x <= 59)},
                {"60-69", calificaciones.Count(x => x >= 60 && x <= 69)},
                {"70-79", calificaciones.Count(x => x >= 70 && x <= 79)},
                {"80-89", calificaciones.Count(x => x >= 80 && x <= 89)},
                {"90-100", calificaciones.Count(x => x >= 90)}
            };
        }
    }
}