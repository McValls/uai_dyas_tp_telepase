using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Telepase_BLL;

namespace WindowsFormsApp1
{
    public partial class Resumen : Form
    {

        private TelepaseBLL telepaseBLL;

        public Resumen(TelepaseBLL telepaseBLL)
        {
            InitializeComponent();
            this.telepaseBLL = telepaseBLL;
            this.telepaseBLL.OnChangeEvent += RecargarResumen;

        }

        private void Resumen_Load(object sender, EventArgs e)
        {
            RecargarResumen();
        }

        private void RecargarResumen()
        {
            totalRecaudadoTextBox.Text = telepaseBLL.TotalRecaudado().ToString();

            totalRecaudadoPorCategoriaDataGridView.DataSource = telepaseBLL.TotalRecaudadoPorCategoria()
                .Select(claveValor => new TotalRecaudadoPorCategoriaDataSource(claveValor.Key, claveValor.Value))
                .ToList();

            BuscarCantidadVehiculos();
        }

        private void buscarCantidadVehiculosBtn_Click(object sender, EventArgs e)
        {
            BuscarCantidadVehiculos();
        }

        private void BuscarCantidadVehiculos()
        {
            try
            {
                if (DateTime.TryParse(filtroFecha.Text, out _) &&
                    TimeSpan.TryParse(filtroHoraDesdeTextBox.Text, out _) &&
                    TimeSpan.TryParse(filtroHoraHastaTextBox.Text, out _))
                {
                    DateTime fecha = DateTime.Parse(filtroFecha.Text);
                    TimeSpan horaInicio = TimeSpan.Parse(filtroHoraDesdeTextBox.Text);
                    TimeSpan horaFin = TimeSpan.Parse(filtroHoraHastaTextBox.Text);

                    cantidadVehiculosTextBox.Text = telepaseBLL.VehiculosFranjaHoraria(fecha, horaInicio, horaFin).ToString();
                }
                else
                {
                    cantidadVehiculosTextBox.Text = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Si el que se está cerrando es el MDI Parent, dejamos pasar
            if (e.CloseReason == CloseReason.MdiFormClosing)
            {
                base.OnFormClosing(e);
                return;
            }

            // En cualquier otro caso, cancelamos el cierre
            e.Cancel = true;
        }
        private class TotalRecaudadoPorCategoriaDataSource
        {
            private string categoria;
            private decimal importe;

            public TotalRecaudadoPorCategoriaDataSource(string categoria, decimal importe)
            {
                this.categoria = categoria;
                this.importe = importe;
            }

            public string Categoria { get => categoria; set => categoria = value; }
            public decimal Importe { get => importe; set => importe = value; }
        }
    }
}
