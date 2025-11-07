using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace EXPOSICION
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            dgvDatos.Columns.Add("Nombre", "Nombre");
            dgvDatos.Columns.Add("NumeroCamiseta", "Número de Camiseta");
            dgvDatos.Columns.Add("PrecisionTiros", "Precisión de Tiros (%)");
            dgvDatos.ReadOnly = true;
            this.MaximizeBox = false;


        }

        List<Futbolista> futbolistas = new List<Futbolista>();




        private void btnInseertar_Click(object sender, EventArgs e)
        {
            try
            {
                string nombre = Interaction.InputBox("Ingrese el nombre del futbolista:");
                int numeroCamiseta = int.Parse(Interaction.InputBox("Ingrese el número de camiseta del futbolista:"));
                double tirosAPorteria = double.Parse(Interaction.InputBox("Ingrese el número de tiros a portería del futbolista:"));
                double tirosTotales = double.Parse(Interaction.InputBox("Ingrese el total de tiros del futbolista:"));
                double precisionTiros = (tirosAPorteria / tirosTotales) * 100;

                foreach (Futbolista f in futbolistas)
                {
                    if (f.NumeroCamiseta == numeroCamiseta)
                    {
                        MessageBox.Show("Ya existe un futbolista con ese dorsal. Por favor, ingrese un nombre diferente.", "Error");
                        return;
                    }
                }

                Futbolista nuevoFutbolista = new Futbolista(nombre, numeroCamiseta, precisionTiros);
                futbolistas.Add(nuevoFutbolista);
                DataGrid();
            }
            catch (Exception)
            {

                MessageBox.Show("Error en los datos ingresados. Por favor, intente de nuevo.", "Error");
            }
           


        }

        private void DataGrid()
        {
            dgvDatos.Rows.Clear();


            foreach (Futbolista f in futbolistas)
            {
                dgvDatos.Rows.Add(f.Nombre, f.NumeroCamiseta, f.PrecisionTiros.ToString("0.00"));
            }
        }

       

        private void btnOrdenar_Click_1(object sender, EventArgs e)
        {
            if (futbolistas.Count == 0)
            {
                MessageBox.Show("No hay datos para ordenar.", "Advertencia");
                return;
            }

            Bubble_Sort bubbleSort = new Bubble_Sort();
            bubbleSort.AcomodarPorPrecision(futbolistas);
            DataGrid();
        }
    }
}
