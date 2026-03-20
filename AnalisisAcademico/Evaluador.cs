using System;
using System.Collections.Generic;
using System.Linq;

namespace AnalisisAcademico
{
    public class Evaluador
    {
        Estadistica est = new Estadistica();

        public string DesempenoIndividual(double calificacion, double promedio, double desv)
        {
            if (calificacion > promedio + desv) return "Excelente";
            if (calificacion >= promedio) return "Bueno";
            if (calificacion >= promedio - desv) return "Regular";
            return "Deficiente";
        }

        public List<string> EvaluarGrupo(List<double> calificaciones)
        {
            double prom = est.PromedioGrupo(calificaciones);
            double desv = est.DesviacionEstandar(calificaciones);

            List<string> resultados = new List<string>();

            foreach (double c in calificaciones)
            {
                resultados.Add(DesempenoIndividual(c, prom, desv));
            }

            return resultados;
        }
    }
}