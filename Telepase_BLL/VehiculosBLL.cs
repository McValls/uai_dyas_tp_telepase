using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telepase_BE;
using Telepase_DAL;

namespace Telepase_BLL
{
    public class VehiculosBLL
    {
        private VehiculoMapper vehiculoMapper;
        public delegate void OnChangeDelegate();
        public event OnChangeDelegate OnChangeEvent;

        public VehiculosBLL()
        {
            this.vehiculoMapper = new VehiculoMapper();
        }

        public List<Vehiculo> ListarVehiculos()
        {
            return vehiculoMapper.Listar();
        }

        public void CrearVehiculo(Vehiculo vehiculo)
        {
            int affectedRows = vehiculoMapper.Insertar(vehiculo);
            if (affectedRows == 0)
            {
                throw new Exception("No se puso crear el vehículo");
            }

            OnChangeEvent();
        }

        public void EditarVehiculo(Vehiculo vehiculo)
        {
            int affectedRows = vehiculoMapper.Editar(vehiculo);
            if (affectedRows == 0)
            {
                throw new Exception("No se puso editar el vehículo");
            }
            OnChangeEvent();
        }

        public void EliminarVehiculo(string patente)
        {
            int affectedRows = vehiculoMapper.Eliminar(patente);
            if (affectedRows == 0)
            {
                throw new Exception("No se puso eliminar el vehículo");
            }
            OnChangeEvent();
        }
    }
}
