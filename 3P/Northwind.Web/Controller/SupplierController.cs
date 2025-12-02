using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using NorthwindPages;
using NorthwindSQLiteEntity;
using NorthwindDataContext;

public class SupplierController : Controller
{
    // GET: Supplier
    public ActionResult Index()
    {
        return View();
    }

    // GET: Supplier/Create
    public IActionResult Create()
    {
        return View("Suppliers");
    }

    // POST: Supplier/Create
    [HttpPost]
[ValidateAntiForgeryToken]
public IActionResult Create(SupplierModel model)
{
    if (ModelState.IsValid)
    {
        using (Northwind db = new Northwind())
        {
            Supplier supplier = new Supplier
            {
                CompanyName = model.CompanyName!,
                ContactName = model.ContactName,
                Phone = model.Phone
            };

            db.Suppliers!.Add(supplier);
            db.SaveChanges();

            foreach(var suppliers in db.Suppliers!)
                {
                    WriteLine($"{suppliers.SupplierId}");
                    WriteLine($"{suppliers.CompanyName}");
                    WriteLine($"{suppliers.ContactName}");
                    WriteLine($"{suppliers.Phone}");
                }

            // Redireccionar a la acción Index después de agregar el proveedor
            return RedirectToAction("Index", "Pages");
        }
    }

    // Si hay errores de validación, vuelve a la vista Create con el modelo
    return View("Create", model);
}
}
