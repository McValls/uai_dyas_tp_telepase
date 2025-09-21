using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Telepase_BE
{
    public class Categoria
    {
        private int id;
        private string descripción;
        private decimal valor;

        public Categoria(int id, string descripción, decimal valor)
        {
            this.Id = id;
            this.Descripción = descripción;
            this.Valor = valor;
        }

        public int Id { get => id; set => id = value; }
        public string Descripción { get => descripción; set => descripción = value; }
        public decimal Valor { get => valor; set => valor = value; }
    }
}
