using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Telepase_BE
{
    public class Vehiculo
    {
        private string patente;
        private string marca;
        private string modelo;
        private TipoVehiculo tipoVehiculo;

        public Vehiculo(string patente, string marca, string modelo, TipoVehiculo tipoVehiculo)
        {
            this.Patente = patente;
            this.Marca = marca;
            this.Modelo = modelo;
            this.TipoVehiculo = tipoVehiculo;
        }

        public string Patente { get => patente; set => patente = value; }
        public string Marca { get => marca; set => marca = value; }
        public string Modelo { get => modelo; set => modelo = value; }
        public TipoVehiculo TipoVehiculo { get => tipoVehiculo; set => tipoVehiculo = value; }

        public decimal CalcularImporte()
        {
            return TipoVehiculo.CalcularImporte();
        }
    }
}
