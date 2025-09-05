using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ConsultaCliente.Models;
namespace ConsultaCliente.Controllers
{
    public class AlumnosController : Controller
    {
        private ClienteContext db = new ClienteContext();
    
        // GET: Alumnos
        public ActionResult Index()
        {
            var alumnos = db.Alumnos.ToList();
            return View(alumnos);
        }
    }
}