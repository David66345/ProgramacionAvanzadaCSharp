using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using NorthwindSQLiteEntity;
using NorthwindDataContext;
using PracticaWebSupplier.Models;

namespace PracticaWebSupplier.Controllers;

public class HomeController : Controller
{
      // GET: Home
    public ActionResult Index()
    {
        return View();
    }

    public IActionResult Insert()
    {
        return View("Insert");
    }

    [HttpPost]
    public ActionResult Supplier(SupplierModel model)
        {
            using (Northwind db = new Northwind())
            {
                Supplier supplier = new Supplier();
                supplier.CompanyName = model.CompanyName;
                supplier.ContactName = model.ContactName;
                supplier.Phone = model.Phone;
                db.Suppliers.Add(supplier);
                db.SaveChanges();
                return View("Insert");
            }
        }   
}
