using System;
using System.Data;
using System.Data.SqlClient;
using Telepase_BE;

namespace Telepase_DAL
{
    public class TiposVehiculosMapper: Mapper<Telepase_BE.TipoVehiculo, int>
    {
        CategoriaMapper categoriaMapper;
        public TiposVehiculosMapper() : base(
            "id",
            "ObtenerTiposVehiculos",
            null,
            null,
            null)
        {
            this.categoriaMapper = new CategoriaMapper();
        }

        internal override SqlParameter[] ParseData(Telepase_BE.TipoVehiculo data)
        {
            throw new NotImplementedException();
        }

        internal override Telepase_BE.TipoVehiculo ParseRow(DataRow row)
        {
            int id = int.Parse(row["tipo_vehiculo_id"].ToString());
            string descripcion = row["tipo_vehiculo_descripcion"].ToString();
            Categoria categoria = categoriaMapper.ParseRow(row);

            return new TipoVehiculo(id, descripcion, categoria);
        }
    }
}
