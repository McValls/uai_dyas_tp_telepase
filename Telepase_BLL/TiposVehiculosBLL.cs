using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telepase_BE;
using Telepase_DAL;

namespace Telepase_BLL
{
    public class TiposVehiculosBLL
    {
        TiposVehiculosMapper tiposVehiculosMapper;

        public TiposVehiculosBLL()
        {
            this.tiposVehiculosMapper = new TiposVehiculosMapper();
        }

        public List<TipoVehiculo> ListarTiposVehiculos()
        {
            return tiposVehiculosMapper.Listar();
        }
    }
}
