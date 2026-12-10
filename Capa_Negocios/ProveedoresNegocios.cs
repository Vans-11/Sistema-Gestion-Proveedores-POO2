using Capa_Datos;
using Capa_Entidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa_Negocios
{
    public class ProveedoresNegocios
    {
        ProveedoresDatos dao = new ProveedoresDatos();
        public List<Proveedores> traerProveedor()
        {
            return dao.traerProveedores();
        }
        public string GrabarProveedores(Proveedores obj)
        {
            try
            {
                return dao.grabarProveedores(obj);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }   
        public string EliminarProveedores(string IdProveedor)
        {
            try
            {
                return dao.eliminarProveedores(IdProveedor);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}

