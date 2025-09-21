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
    public class CategoriaMapper: Mapper<Telepase_BE.Categoria, int>
    {
        public CategoriaMapper() : base(
            "id",
            "ObtenerCategorias",
            null, null, null)
        {

        }

        internal override SqlParameter[] ParseData(Categoria data)
        {
            throw new NotImplementedException();
        }

        internal override Categoria ParseRow(DataRow row)
        {
            int id = int.Parse(row["categoria_id"].ToString());
            string descripcion = row["categoria_descripcion"].ToString();
            decimal valor = decimal.Parse(row["categoria_valor"].ToString());

            return new Categoria(id, descripcion, valor);
        }
    }
}
