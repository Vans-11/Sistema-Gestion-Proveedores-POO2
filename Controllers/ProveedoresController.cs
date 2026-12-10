using System;
using Capa_Entidad;
using Capa_Negocios;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Pregunta1.Controllers
{
    public class ProveedoresController : Controller
    {
        ProveedoresNegocios pro_neg = new ProveedoresNegocios();
        PaisesNegocio pais_neg = new PaisesNegocio();

        // GET: Proveedores
        public ActionResult IndexProveedor()
        {
            var listado = pro_neg.traerProveedor();
            ViewBag.contador = listado.Count;
            return View(listado);
        }


        // GET: Proveedores/Create
        public ActionResult CreateProveedores(Proveedores obj)
        {
            ViewBag.paises = new SelectList(pais_neg.traerPaises(), "IdPais", "NombrePais");
            try
            {
                if (ModelState.IsValid)
                {
                    TempData["Mensaje"] = pro_neg.GrabarProveedores(obj);
                    return RedirectToAction("IndexProveedor");
                }
            }
            catch { }
            return View(obj);
        }

        // POST: Proveedores/Create
        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {

                return RedirectToAction("IndexProveedor");
            }
            catch
            {
                return View();
            }
        }

        // GET: Proveedores/Delete/5
        public ActionResult DeleteProveedores(string id)
        {
            var buscado = pro_neg.traerProveedor().Find(c => c.IdProveedor == id);
            return View(buscado);
        }

        // POST: Proveedores/Delete/5
        [HttpPost]
        public ActionResult DeleteProveedores(string id, FormCollection collection)
        {
            var buscado = pro_neg.traerProveedor().Find(c => c.IdProveedor == id);
            try
            {
                TempData["Mensaje"] = pro_neg.EliminarProveedores(id);
                return RedirectToAction("IndexProveedor");
            }
            catch
            {
                return View(buscado);
            }
        }
    }
}
