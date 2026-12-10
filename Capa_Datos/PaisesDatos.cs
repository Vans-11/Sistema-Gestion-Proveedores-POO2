using Capa_Entidad;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa_Datos
{
    public class PaisesDatos
    {
        string cadcnx = ConfigurationManager.ConnectionStrings["cn1"].ConnectionString;
        public List<Paises> traerPaises()
        {
            var lista = new List<Paises>();
            DataTable tabla = new DataTable();
            using (SqlDataAdapter adp = new SqlDataAdapter("PA_ListarPaises", cadcnx))
            {
                adp.Fill(tabla);
            }
            string json = JsonConvert.SerializeObject(tabla);
            lista = JsonConvert.DeserializeObject<List<Paises>>(json);
            return lista;
        }

    }
}
