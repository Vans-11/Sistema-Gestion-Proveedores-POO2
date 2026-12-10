using Capa_Datos;
using Capa_Entidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa_Negocios
{
    public class PaisesNegocio
    {
        PaisesDatos dao = new PaisesDatos();
        public List<Paises> traerPaises()
        {
            return dao.traerPaises();
        }

    }
}
