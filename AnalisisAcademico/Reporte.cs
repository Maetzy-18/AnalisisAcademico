using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AnalisisAcademico
{
    public class Reporte
    {
        Estadistica est = new Estadistica();
        Evaluador eva = new Evaluador();

        public string GenerarReporte(List<double> calificaciones)
        {
            double prom = est.PromedioGrupo(calificaciones);
            double med = est.Mediana(calificaciones);
            double desv = est.DesviacionEstandar(calificaciones);
            var dist = est.Distribucion(calificaciones);
            var desemp = eva.EvaluarGrupo(calificaciones);

            StringBuilder sb = new StringBuilder();

            sb.AppendLine("REPORTE DE ANALISIS ACADEMICO \n");
            sb.AppendLine($"Promedio del grupo: {prom:F2}");
            sb.AppendLine($"Mediana: {med:F2}");
            sb.AppendLine($"Desviación Estándar: {desv:F2}\n");

            sb.AppendLine("Distribución de calificaciones:");
            foreach (var d in dist)
                sb.AppendLine($"{d.Key}: {d.Value} alumnos");

            sb.AppendLine("\nDesempeño individual:");
            for (int i = 0; i < calificaciones.Count; i++)
                sb.AppendLine($"Alumno {i + 1}: {calificaciones[i]} → {desemp[i]}");

            return sb.ToString();
        }
    }
}
