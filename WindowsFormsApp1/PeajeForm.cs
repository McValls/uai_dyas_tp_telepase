using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Telepase_BE;
using Telepase_BLL;

namespace WindowsFormsApp1
{
    public partial class PeajeForm : Form
    {
        private VehiculosBLL vehiculosBLL;
        private TelepaseBLL telepaseBLL;
        public PeajeForm(VehiculosBLL vehiculosBLL, TelepaseBLL telepaseBLL)
        {
            InitializeComponent();
            this.vehiculosBLL = vehiculosBLL;
            this.telepaseBLL = telepaseBLL;

            this.telepaseBLL.OnChangeEvent += RefrescarTabla;
            this.vehiculosBLL.OnChangeEvent += RefrescarCombo;
        }

        private void PeajeForm_Load(object sender, EventArgs e)
        {
            RefrescarTabla();
            RefrescarCombo();
        }

        private void telepaseBtn_Click(object sender, EventArgs e)
        {
            Vehiculo vehiculo = (Vehiculo)patentesComboBox.SelectedItem;
            DateTime fechaYHora = DateTime.Now;
            decimal importe = vehiculo.CalcularImporte();

            Telepase telepase = new Telepase(fechaYHora, vehiculo, importe);
            try
            {
                telepaseBLL.InsertarTelepase(telepase);
            } catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void RefrescarTabla()
        {
            telepaseDataGridView.DataSource = telepaseBLL.ListarTelepases()
                .Select(t => new TelepaseDataSource(t)).ToList();
        }

        private void RefrescarCombo()
        {
            patentesComboBox.DataSource = vehiculosBLL.ListarVehiculos();
            patentesComboBox.DisplayMember = "patente";
        }

        private class TelepaseDataSource
        {
            private int id;
            private DateTime fecha;
            private TimeSpan hora;
            private string patente;
            private decimal importe;

            public TelepaseDataSource(Telepase telepase)
            {
                this.id = telepase.Id;
                this.fecha = telepase.FechaYHora.Date;
                this.hora = telepase.FechaYHora.TimeOfDay;
                this.patente = telepase.Vehiculo.Patente;
                this.importe = telepase.Importe;
            }

            public int Id { get => id; set => id = value; }
            public DateTime Fecha { get => fecha; set => fecha = value; }
            public TimeSpan Hora { get => hora; set => hora = value; }
            public string Patente { get => patente; set => patente = value; }
            public decimal Importe { get => importe; set => importe = value; }
        }
    }
}
