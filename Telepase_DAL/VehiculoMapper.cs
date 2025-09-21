using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telepase_BE;

namespace Telepase_DAL
{
    public class VehiculoMapper : Mapper<Telepase_BE.Vehiculo, string>
    {

        private TiposVehiculosMapper tiposVehiculosMapper;

        public VehiculoMapper() : base(
            "patente", 
            "ObtenerVehiculos", 
            "InsertarVehiculos", 
            "EditarVehiculos", 
            "EliminarVehiculos")
        {
            this.tiposVehiculosMapper = new TiposVehiculosMapper();
        }

        internal override SqlParameter[] ParseData(Vehiculo data)
        {
            SqlParameter[] parametros = new SqlParameter[4];
            parametros[0] = new SqlParameter("@patente", data.Patente);
            parametros[1] = new SqlParameter("@marca", data.Marca);
            parametros[2] = new SqlParameter("@modelo", data.Modelo);
            parametros[3] = new SqlParameter("@id_tipo_vehiculo", data.TipoVehiculo.Id);

            return parametros;
        }

        internal override Vehiculo ParseRow(DataRow row)
        {
            string patente = row["patente"].ToString();
            string marca = row["marca"].ToString();
            string modelo = row["modelo"].ToString();
            TipoVehiculo tipoVehiculo = tiposVehiculosMapper.ParseRow(row);

            return new Vehiculo(patente, marca, modelo, tipoVehiculo);
        }
    }
}
