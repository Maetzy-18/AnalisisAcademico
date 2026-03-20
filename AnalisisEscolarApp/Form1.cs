using AnalisisAcademico;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace AnalisisEscolarApp
{
    public partial class Form1 : Form
    {
        Reporte rep = new Reporte();

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                List<double> calificaciones = txtCalificaciones.Text
                    .Split(',')
                    .Select(x => double.Parse(x.Trim()))
                    .ToList();

                string reporte = rep.GenerarReporte(calificaciones);

                txtReporte.Text = reporte;
            }
            catch
            {
                MessageBox.Show("Error: revisa las calificaciones. Formato: 80, 70, 95");
            }
        }

        /*private void button1_Click(object sender, EventArgs e)
        {

        }*/
    }
}