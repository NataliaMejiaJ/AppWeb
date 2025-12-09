using System.Diagnostics;
using AppWeb1.Models;
using Microsoft.AspNetCore.Mvc;

namespace AppWeb1.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult List()
        {
            // conexion y ejecucion de consulta a la base de datos
            List<ProductModel> products = new List<ProductModel> {
        new ProductModel { Id = 1, Name = "Product A", Price = 10.0m },
        new ProductModel { Id = 2, Name = "Product B", Price = 20.0m },
        new ProductModel { Id = 3, Name = "Product C", Price = 30.0m }
         };
            return View(products);
        }

        [HttpGet]
        public IActionResult Insert() 
        {
            IActionResult result = this.View();
            return View();
        }

        [HttpPost]
        public IActionResult Insert(ProductModel model)
        {
            if (!this.ModelState.IsValid)
            {
                //Logica para insertar un producto en la base de datos
                return this.RedirectToAction("Insert"); //Para llevarlo a la pagiina principal se podria usar Index o list para verlo
            }
            else
            {
                return this.View(model);
            }
                                  
            
        }


    }
}
