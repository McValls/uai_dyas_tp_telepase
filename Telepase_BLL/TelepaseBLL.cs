using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Telepase_BE;
using Telepase_DAL;

namespace Telepase_BLL
{
    public class TelepaseBLL
    {
        private TelepaseMapper telepaseMapper;
        public delegate void OnChangeDelegate();
        public event OnChangeDelegate OnChangeEvent;

        public TelepaseBLL()
        {
            this.telepaseMapper = new TelepaseMapper();
        }

        public decimal TotalRecaudado()
        {
            return telepaseMapper.TotalRecaudado();
        }

        public Dictionary<string, decimal> TotalRecaudadoPorCategoria()
        {
            return telepaseMapper.TotalRecaudadoPorCategoria();
        }

        public int VehiculosFranjaHoraria(DateTime fecha, TimeSpan horaInicio, TimeSpan horaFin)
        {
            return telepaseMapper.VehiculosFranjaHoraria(fecha, horaInicio, horaFin);
        }

        public void InsertarTelepase(Telepase telepase)
        {
            int affectedRows = telepaseMapper.Insertar(telepase);
            if (affectedRows == 0)
            {
                throw new Exception("No se pudo registrar el telepase");
            }
            OnChangeEvent();
        }

        public List<Telepase> ListarTelepases()
        {
            return this.telepaseMapper.Listar();
        }
    }
}
