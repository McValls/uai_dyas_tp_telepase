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
    public partial class VehiculoForm : Form
    {
        private VehiculosBLL vehiculosBLL;
        private TiposVehiculosBLL tiposVehiculosBLL;
        public VehiculoForm(VehiculosBLL vehiculosBLL, TiposVehiculosBLL tiposVehiculosBLL)
        {
            InitializeComponent();
            this.vehiculosBLL = vehiculosBLL;
            this.tiposVehiculosBLL = tiposVehiculosBLL;

            this.vehiculosBLL.OnChangeEvent += RefrescarTabla;
        }

        private void VehiculoForm_Load(object sender, EventArgs e)
        {
            List<TipoVehiculo> tiposVehiculos = tiposVehiculosBLL.ListarTiposVehiculos();
            tipoVehiculoComboBox.DataSource = tiposVehiculos;
            tipoVehiculoComboBox.DisplayMember = "descripcion";

            tipoVehiculo.DataSource = tiposVehiculos;
            tipoVehiculo.DisplayMember = "descripcion";
            tipoVehiculo.ValueMember = "id";
            
            RefrescarTabla();
        }

        private void crearVehiculoButton_Click(object sender, EventArgs e)
        {
            string patente = patenteTextBox.Text;
            string marca = marcaTextBox.Text;
            string modelo = modeloTextBox.Text;
            TipoVehiculo tipoVehiculo = (TipoVehiculo)tipoVehiculoComboBox.SelectedItem;

            Vehiculo vehiculo = new Vehiculo(patente, marca, modelo, tipoVehiculo);

            try
            {
                vehiculosBLL.CrearVehiculo(vehiculo);
            } catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void RefrescarTabla()
        {
            vehiculosDataGridView.DataSource = vehiculosBLL.ListarVehiculos().Select(v => new VehiculoDataSource(v)).ToList();
        }

        private void vehiculosDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (vehiculosDataGridView.Columns[e.ColumnIndex].HeaderText == "Editar")
            {
                HandleEditar((VehiculoDataSource)vehiculosDataGridView.Rows[e.RowIndex].DataBoundItem);
            }
            if (vehiculosDataGridView.Columns[e.ColumnIndex].HeaderText == "Eliminar")
            {
                HandleEliminar((VehiculoDataSource)vehiculosDataGridView.Rows[e.RowIndex].DataBoundItem);
            }

        }

        private void HandleEditar(VehiculoDataSource vehiculoDS)
        {
            Vehiculo vehiculo = new Vehiculo(vehiculoDS.Patente, vehiculoDS.Marca, vehiculoDS.Modelo, new TipoVehiculo(vehiculoDS.IdTipoVehiculo));
            this.vehiculosBLL.EditarVehiculo(vehiculo);
        }

        private void HandleEliminar(VehiculoDataSource vehiculoDS)
        {
            this.vehiculosBLL.EliminarVehiculo(vehiculoDS.Patente);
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
        private class VehiculoDataSource
        {
            private string patente;
            private string marca;
            private string modelo;
            private int idTipoVehiculo;

            public VehiculoDataSource(Vehiculo vehiculo)
            {
                this.Patente = vehiculo.Patente;
                this.Marca = vehiculo.Marca;
                this.Modelo = vehiculo.Modelo;
                this.IdTipoVehiculo = vehiculo.TipoVehiculo.Id;
            }

            public string Patente { get => patente; set => patente = value; }
            public string Marca { get => marca; set => marca = value; }
            public string Modelo { get => modelo; set => modelo = value; }
            public int IdTipoVehiculo { get => idTipoVehiculo; set => idTipoVehiculo = value; }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
