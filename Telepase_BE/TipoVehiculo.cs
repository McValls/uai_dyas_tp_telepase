using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Telepase_BE
{
    public class TipoVehiculo
    {
        private int id;
        private string descripcion;
        private Categoria categoria;

        public TipoVehiculo(int id)
        {
            this.Id = id;
        }

        public TipoVehiculo(int id, string descripcion, Categoria categoria)
        {
            this.Id = id;
            this.Descripcion = descripcion;
            this.Categoria = categoria;
        }

        public int Id { get => id; set => id = value; }
        public string Descripcion { get => descripcion; set => descripcion = value; }
        public Categoria Categoria { get => categoria; set => categoria = value; }

        internal decimal CalcularImporte()
        {
            return Categoria.Valor;
        }
    }
}
