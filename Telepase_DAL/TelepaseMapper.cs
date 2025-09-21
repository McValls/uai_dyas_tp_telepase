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
    public class TelepaseMapper: Mapper<Telepase, int>
    {
        private VehiculoMapper vehiculoMapper;
        public TelepaseMapper() : base(
            "id",
            "ObtenerTelepases",
            "InsertarTelepase",
            null,
            null)
        {
            this.vehiculoMapper = new VehiculoMapper();
        }

        public decimal TotalRecaudado()
        {
            DataTable dataTable = acceso.Leer("TotalRecaudado");
            if (dataTable.Rows.Count > 0)
            {
                return decimal.Parse(dataTable.Rows[0]["telepase_importe"].ToString());
            }
            return 0;
        }

        public Dictionary<string, decimal> TotalRecaudadoPorCategoria()
        {
            DataTable dataTable = acceso.Leer("TotalRecaudadoPorCategoria");
            Dictionary<string, decimal> results = new Dictionary<string, decimal>();
            foreach (DataRow row in dataTable.Rows)
            {
                decimal importe = decimal.Parse(row["telepase_importe"].ToString());
                string categoria = row["categoria_descripcion"].ToString();

                results.Add(categoria, importe);
            }
            return results;
        }

        public int VehiculosFranjaHoraria(DateTime fecha, TimeSpan horaInicio, TimeSpan horaFin)
        {
            SqlParameter[] parametros = new SqlParameter[3];
            parametros[0] = new SqlParameter("@fecha", fecha.Date);
            parametros[1] = new SqlParameter("@hora_inicio", horaInicio);
            parametros[2] = new SqlParameter("@hora_fin", horaFin);

            DataTable dataTable = acceso.Leer("VehiculosFranjaHoraria", parametros);
            if (dataTable.Rows.Count > 0)
            {
                return int.Parse(dataTable.Rows[0]["cantidad_vehiculos"].ToString());
            }
            return 0;
        }

        internal override SqlParameter[] ParseData(Telepase data)
        {
            SqlParameter[] parametros = new SqlParameter[4];
            parametros[0] = new SqlParameter("@patente", data.Vehiculo.Patente);
            parametros[1] = new SqlParameter("@fecha", data.FechaYHora.Date);
            parametros[2] = new SqlParameter("@hora", data.FechaYHora.TimeOfDay);
            parametros[3] = new SqlParameter("@importe", data.Importe);

            return parametros;
        }
        internal override Telepase ParseRow(DataRow row)
        {
            int id = int.Parse(row["telepase_id"].ToString());
            DateTime fecha = DateTime.Parse(row["telepase_fecha"].ToString());
            TimeSpan hora = TimeSpan.Parse(row["telepase_hora"].ToString());
            DateTime fechaYHora = fecha.Add(hora);
            decimal importe = decimal.Parse(row["telepase_importe"].ToString());
            Vehiculo vehiculo = vehiculoMapper.ParseRow(row);

            return new Telepase(id, fechaYHora, vehiculo, importe);
        }
    }
}
