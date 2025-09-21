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
    public partial class TelepaseForm : Form
    {
        private VehiculosBLL vehiculosBLL;
        private List<Form> formsActivos;
        private List<Form> formsDisponibles;
        public TelepaseForm(VehiculosBLL vehiculosBLL, List<Form> forms)
        {
            InitializeComponent();
            formsDisponibles = forms;
            this.vehiculosBLL = vehiculosBLL;

            formsActivos = new List<Form>();
        }

        private void vehículosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            initForm(form => form is VehiculoForm);
        }
        private void resumenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            initForm(form => form is Resumen);
        }

        private void TelepaseForm_Load(object sender, EventArgs e)
        {
            Form peajeForm = this.formsActivos.FindLast(form => form is PeajeForm);
            if (peajeForm == null)
            {
                peajeForm = this.formsDisponibles.FindLast(form => form is PeajeForm);
                peajeForm.MdiParent = this;
                peajeForm.Show();
                peajeForm.FormClosed += (s, ev) => TelepaseForm_Load(s, ev);
            }
            peajeForm.Activate();
        }

        private void initForm(Predicate<Form> predicate) 
        {
            Form form = this.formsActivos.FindLast(predicate);
            if (form == null)
            {
                form = seleccionarFormHijo(this.formsDisponibles.FindLast(predicate));
            }
            form.Activate();
        }

        private Form seleccionarFormHijo(Form form)
        {
            form.MdiParent = this;
            form.Show();
            form.FormClosed += (s, e) => this.formsActivos.Remove(form);
            this.formsActivos.Add(form);
            return form;
        }

    }
}
