using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using NorthwindSQLiteEntity;
using NorthwindDataContext;

partial class Program
{
    static void ListProducts(int[]? productsIdHighlight = null)
    {
        using(Northwind db = new())
        {
            if(db.Products is null || (!db.Products.Any())) // Para revisar si no esta vacio o es null
            {
                Fail("There are no products");
            }
            
            WriteLine("{0,-3} | {1,-35} | {2,8} | {3,5} | {4}","Id","Product Name","Cost","Stock","Disc.");

            foreach(var product in db.Products)
            {
                ConsoleColor backgroundColor = ForegroundColor;
                if((productsIdHighlight is not null) && productsIdHighlight.Contains(product.ProductId))
                {
                    ForegroundColor = ConsoleColor.Green;
                }

                WriteLine($"{product.ProductId,-3} | {product.ProductName,-35} | {product.Cost:#,#0.00,8} | {product.Stock,5} | {product.Discontinued}");
                ForegroundColor = backgroundColor;
            }
        }
    }

    // CRUD, Create, Read, Update, Delete
    // Tuplas: regresa dos
    // - Dos retornos, el primero affected que son las columnas afectadas y el segundo es el Id
    /*static (int affected, int productId) AddProduct(int categoryId, string productName, decimal? price)
    {
        using(Northwind db = new())
        {
            if(db.Products is null) return (0,0); // retorna
            Product p = new() // Se crea el objeto con los atributos que se desean ingresar
            {
                CategoryId = categoryId,
                ProductName = productName,
                Cost = price,
                Stock = 72 
            } ;

            EntityEntry<Product> entity = db.Products.Add(p); 
            // EntityEntry<objeto> lo que hace es identificar la pk para añadir el siguiente registro, como si se hiciera un Auto_Increment

            // Cualquier Create, Delete, Update es una transacciones, menos Read
            WriteLine($"State : {entity.State}, ProductId : {p.ProductId}");

            // 
            int affected = db.SaveChanges(); // Metodo que se encarga de guardar y regresar la cantidad de ROW afectadas
            WriteLine($"State : {entity.State}, ProductId : {p.ProductId}");

            return(affected, p.ProductId); // Se retorna la tupla
        }
    }

    //Update
    static (int affected, int productId) IncreasePrductPrice(string productNameStartsWith, decimal amount)
    {
        using(Northwind db = new())
        {
            if(db.Products is null) return(0,0);
            
            // Get the first Product whose name starts with
            // productNameStartsWith
            Product updateProduct = db.Products.First(p => p.ProductName.StartsWith(productNameStartsWith)); // First y 
            updateProduct.Cost = amount;
            int affected = db.SaveChanges();
            return (affected, updateProduct.ProductId);
        }
    }*/

    //If you create the Update, you create the Delete basically
    static int DeleteProducts(string productStartsWith)
    {
        using(Northwind db = new())
        {
            IQueryable<Product> products = db.Products!.
            Where(p => p.ProductName.StartsWith(productStartsWith));

            if((products is null) || (!products.Any()))
            {
                WriteLine("No products found to delete");
            }
            else
            {
                if(db.Products is null) return 0;
                db.Products.RemoveRange(products);
            }

            int affected = db.SaveChanges();
            return affected;
        }
    }
    
    // Funciones de la practica 1 que se entrego el lunes
    // Tuplas: regresa dos
    // - Dos retornos, el primero affected que son las columnas afectadas y el segundo es el Id
    // Create
    static (int affected, int productId) AddProduct(Product product)
    {
        using(Northwind db = new())
        {
            if(db.Products is null) return (0,0); // retorna

            EntityEntry<Product> entity = db.Products.Add(product);
            // EntityEntry<objeto> lo que hace es identificar la pk para añadir el siguiente registro, como si se hiciera un Auto_Increment

            // Cualquier Create, Delete, Update es una transacciones, menos Read
            WriteLine($"State : {entity.State}, ProductId : {product.ProductId}");

            int affected = db.SaveChanges(); // Metodo que se encarga de guardar y regresar la cantidad de ROW afectadas
            WriteLine($"State : {entity.State}, ProductId : {product.ProductId}");

            return(affected, product.ProductId);
        }
    }

    //Update
    static (int affected, int productId) IncreasePrductPrice(Product product)
    {
        using(Northwind db = new())
        {
            if(db.Products is null) return(0,0);
            
            Product? newProduct = db.Products.FirstOrDefault(p => p.ProductId == product.ProductId);
            // Se utiliza FirstOrDefault para buscar la primer coincidencia con el Id para que sea el registro que queremos actualizar
            newProduct!.ProductName = "Cangreburguer sin pepinillos";
            newProduct.Cost = 250;
            int affected = db.SaveChanges();
            return (affected, newProduct.ProductId);
        }
    }
    
    /*static (int affected, int productId) IncreasePrductPrice(Product product)
    {
        using(Northwind db = new())
        {
            if(db.Products is null) return(0,0);
            
            Product? newProduct = db.Products.FirstOrDefault(p => p.ProductId == product.ProductId);
            // Se utiliza FirstOrDefault para buscar la primer coincidencia con el Id para que sea el registro que queremos actualizar

            // La funcion que deje sin comentar en Program, aplica igual a esta funcion
            // Solo es quitar lo siguiente hasta donde se acabe el switch y hacer la actualizacion que quieres en el objeto
            WriteLine("What do you want to change?");
            WriteLine("1. Product Name");
            WriteLine("2. Cost");
            WriteLine("3. Stock");
            WriteLine("4. Categoty");
            WriteLine("5. Cancelled");
            Write("Choose an option: ");
            string? opcion = ReadLine();
            
            switch(opcion)
            {
                case "1":
                {
                    Write("Product Name : ");
                    string? productName = ReadLine();
                    newProduct!.ProductName = productName;
                    break;
                }
                case "2":
                {
                    string? costString;
                    decimal cost;

                    do
                    {
                        Write("Cost : ");
                        costString = ReadLine();
                    }
                    while(!decimal.TryParse(costString, out cost));

                    newProduct!.Cost = cost;
                    break;
                }
                case "3":
                {
                    string? stockString;
                    short stock;

                    do
                    {
                        Write("Stock : ");
                        stockString = ReadLine();
                    }
                    while(!short.TryParse(stockString, out stock));

                    newProduct!.Stock = stock;
                    break;
                }
                case "4":
                {
                    string? categoryString;
                    int categoryId;
                    do
                    {
                        WriteLine("Enter the number according to the category");
                        WriteLine("1. Beverages");
                        WriteLine("2. Condiments");
                        WriteLine("3. Confections");
                        WriteLine("4. Dairy Products");
                        WriteLine("5. Grains/Cereals");
                        WriteLine("6. Meat/Poultry");
                        WriteLine("7. Produce");
                        WriteLine("8. Seafood");
                        Write("Category : ");
                        categoryString = ReadLine();

                    }
                    while(!int.TryParse(categoryString, out categoryId));

                    newProduct!.CategoryId = categoryId;
                    break;
                }
                case "5":
                    WriteLine("Operation cancelled");
                    break;
                default:
                    WriteLine("Invalid option");
                    break;
            }

            int affected = db.SaveChanges();
            return (affected, newProduct!.ProductId);
        }
    }*/
}