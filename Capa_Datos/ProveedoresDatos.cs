using System;
using Capa_Entidad;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa_Datos
{
    public class ProveedoresDatos
    {
        string cadcnx = ConfigurationManager.ConnectionStrings["cn1"].ConnectionString;
        public List<Proveedores> traerProveedores()
        {
            var lista = new List<Proveedores>();
            DataTable tabla = new DataTable();
            using (SqlDataAdapter adp = new SqlDataAdapter("[PA_Listar_Proveedores]", cadcnx))
            {
                
                adp.Fill(tabla);
            }
            string json = JsonConvert.SerializeObject(tabla);
            lista = JsonConvert.DeserializeObject<List<Proveedores>>(json);
            return lista;
        }
        public string grabarProveedores(Proveedores obj)
        {
            try
            {
                using (SqlConnection cnx = new SqlConnection(cadcnx))
                {
                    cnx.Open();
                    SqlCommand cmd = new SqlCommand("PA_GrabarProveedores", cnx);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdProveedor", obj.IdProveedor);
                    cmd.Parameters.AddWithValue("@NomProveedor", obj.NomProveedor);
                    cmd.Parameters.AddWithValue("@NombreContacto", obj.NombreContacto);
                    cmd.Parameters.AddWithValue("@CargoContacto", obj.CargoContacto);
                    cmd.Parameters.AddWithValue("@Direccion", obj.Direccion);
                    cmd.Parameters.AddWithValue("@IdPais", obj.IdPais);
                    cmd.Parameters.AddWithValue("@Telefono", obj.Telefono);
                    cmd.ExecuteNonQuery();
                }
                return $"Se registro - actualizó al cliente {obj.NomProveedor}";
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public string eliminarProveedores(string IdProveedor)
        {
            try
            {
                using (SqlConnection cnx = new SqlConnection(cadcnx))
                {
                    cnx.Open();
                    SqlCommand cmd = new SqlCommand("PA_EliminarProveedor", cnx);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdProveedor", Convert.ToInt32(IdProveedor));
                    cmd.ExecuteNonQuery();
                }
                return $"Se elimino al cliente {IdProveedor}";


            }
            catch 
            {
                throw;
            }
        }
    }
}

