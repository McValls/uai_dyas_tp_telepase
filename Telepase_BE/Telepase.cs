using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Telepase_BE
{
    public class Telepase
    {
        private int id;
        private DateTime fechaYHora;
        private Vehiculo vehiculo;
        private decimal importe;

        public Telepase(DateTime fechaYHora, Vehiculo vehiculo, decimal importe)
        {
            this.FechaYHora = fechaYHora;
            this.Vehiculo = vehiculo;
            this.Importe = importe;
        }

        public Telepase(int id, DateTime fechaYHora, Vehiculo vehiculo, decimal importe)
        {
            this.Id = id;
            this.FechaYHora = fechaYHora;
            this.Vehiculo = vehiculo;
            this.Importe = importe;
        }

        public int Id { get => id; set => id = value; }
        public DateTime FechaYHora { get => fechaYHora; set => fechaYHora = value; }
        public Vehiculo Vehiculo { get => vehiculo; set => vehiculo = value; }
        public decimal Importe { get => importe; set => importe = value; }
    }
}
