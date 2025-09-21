using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Telepase_BLL;

namespace WindowsFormsApp1
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new TelepaseForm(VehiculosBLL(), Forms()));
        }

        private static VehiculosBLL vehiculosBLL;
        private static TiposVehiculosBLL tiposVehiculosBLL;
        private static TelepaseBLL telepaseBLL;

        private static VehiculosBLL VehiculosBLL()
        {
            if (vehiculosBLL == null)
                vehiculosBLL = new VehiculosBLL();
            return vehiculosBLL;
        }

        private static TiposVehiculosBLL TiposVehiculosBLL()
        {
            if (tiposVehiculosBLL == null)
                tiposVehiculosBLL = new TiposVehiculosBLL();
            return tiposVehiculosBLL;
        }

        private static TelepaseBLL TelepaseBLL()
        {
            if (telepaseBLL == null)
                telepaseBLL = new TelepaseBLL();
            return telepaseBLL;
        }

        private static List<Form> Forms()
        {
            List<Form> forms = new List<Form>();
            forms.Add(new VehiculoForm(VehiculosBLL(), TiposVehiculosBLL()));
            forms.Add(new PeajeForm(VehiculosBLL(), TelepaseBLL()));
            forms.Add(new Resumen(TelepaseBLL()));
            return forms;
        }
    }
}
