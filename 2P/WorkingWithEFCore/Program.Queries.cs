using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking; // CollectionEntry
using WorkingWithEFCore;

partial class Program
{
    static void QueryingCategories()
    {
        using (Northwind db = new())
        {
            // SELECT * FROM Categories AS C
            // LEFT JOIN Products AS P ON P.CategoryId = C.CategoryId
            SectionTitle("Categories and how many products they have: ");
            // IQueryable
            IQueryable<Category>? categories;
            db.ChangeTracker.LazyLoadingEnabled = false;
            Write("Enable eager loading? (Y/N): ");
            bool eagerLoading = (ReadKey(intercept: true).Key == ConsoleKey.Y);
            bool explicitLoading = false;
            WriteLine();
            if(eagerLoading)
            {
                categories = db.Categories?.Include(c => c.Products);
            }
            else
            {
                categories = db.Categories;
                Write("Enable explicit loading? (Y/N): ");
                explicitLoading = (ReadKey(intercept:true).Key == ConsoleKey.Y);
                WriteLine();
            }


            foreach (Category category in categories!)
            {
                if(explicitLoading)
                {
                    Write($"Explicitly load products for {category.CategoryName} (Y/N): ");
                    ConsoleKeyInfo key = ReadKey(intercept: true);
                    WriteLine();
                    if(key.Key == ConsoleKey.Y)
                    {
                        CollectionEntry<Category, Product> products = 
                        db.Entry(category).Collection(category2 => category2.Products!);
                        if(!products.IsLoaded)
                        products.Load();
                    }
                }
                WriteLine($"{category.CategoryName} has {category.Products?.Count} products");
                Info($"Querying Products : {categories.ToQueryString()}");
            }
        }
    }

    static void FilteredInclude()
    {
        using (Northwind db = new())
        {
            SectionTitle("Products with a MINIMUM of units in stock.");
            string? input;
            int stock;
            do
            {
                Write("Enter a minimum dfor units in STOCK: ");
                input = ReadLine();
            } while (!int.TryParse(input, out stock));

            // SELECT * FROM Categories AS C
            // LEFT JOIN PRODUCTS AS P ON P.CategoryId = C.CategoryId
            // WHERE P.Stock >= @Stock
            IQueryable<Category>? categories =
            db.Categories?
            .Include(c => c.Products!.Where(p => p.Stock >= stock));
            if ((categories is null) || !categories.Any())
            {
                Fail("No categories found");
                return;
            }
            foreach (Category category in categories)
            {
                WriteLine($"{category.CategoryName} has {category.Products!.Count} products WITH a minimum of {stock}");
                foreach (Product product in category.Products)
                {
                    WriteLine($"{product.ProductName} has {product.Stock} units in Stock");
                }
            }
        }
    }

    static void QueryingProducts()
    {
        using (Northwind db = new())
        {
            SectionTitle("Products that cost more than a price, highest at top");
            string? input;
            int price;
            do
            {
                Write("Enter a minimum dfor units in STOCK: ");
                input = ReadLine();
            } while (!int.TryParse(input, out price));
            IQueryable<Product>? products =
            db.Products?
            .Where(product => product.Cost > price)
            .OrderByDescending(product => product.Cost);
            if ((products is null) || !products.Any())
            {
                Fail("No products found");
                return;
            }
            foreach (Product product in products)
            {
                WriteLine($"{product.ProductId} : {product.ProductName} costs {product.Cost: $#,##0.00} and has {product.Stock} in stock");
                Info($"Querying Products : {products.ToQueryString()}");
            }
        }
    }
    static void QueryingWithLike()
    {
        using (Northwind db = new())
        {
            SectionTitle("Pattern Matching with Like");
            Write("Enter a part of a product name: ");
            string? input = ReadLine();
            if ((string.IsNullOrWhiteSpace(input)))
            {
                Fail("You did not enter part of a product");
                return;
            }
            // %input%
            IQueryable<Product>? products =
            db.Products?
            .Where(p => EF.Functions.Like(p.ProductName!, $"%{input}%"));
            if ((products is null) || !products.Any())
            {
                Fail("No products found");
                return;
            }
            foreach (Product product in products)
            {
                WriteLine($"{product.ProductName} , has {product.Stock} units in stock. Discontinued? {product.Discontinued}");
                //Info($"Querying Products with Like : {products.ToQueryString()}");
            }
        }
    }

    static void GetRandomProduct()
    {
        using(Northwind db = new())
        {
            SectionTitle("Get a Random product.");
            int? rowCount = db.Products?.Count();
            if(rowCount == null)
            {
                Fail("Products table is empty");
                return;
            }
            Product? p = 
            db.Products?.FirstOrDefault(
                p => p.ProductId == (int)
                (EF.Functions.Random() * rowCount));
            if(p == null)
            {
                Fail("Product not found");
                return;
            }
                WriteLine($"Random product: {p.ProductId} {p.ProductName}");
        }
    }

    static void QueryingCustomersCountry()
    {
        using (Northwind db = new())
        {
            SectionTitle("Clientes agrupados por pais");
            Write("Elija el pais por el que quiere agrupar a los clientes: ");
            string? input = ReadLine();
            if ((string.IsNullOrWhiteSpace(input)))
            {
                Fail("You did not enter part of a product");
                return;
            }
            // %input%
            IQueryable<Customer>? customers =
            db.Customers?
            .Where(c => c.Country == input);

            if ((customers is null) || !customers.Any())
            {
                Fail("No products found");
                return;
            }

            foreach (Customer customer in customers)
            {
                WriteLine($"{customer.CompanyName} es de {customer.Country}");
                //Info($"Querying Products with Like : {products.ToQueryString()}");
            }
        }
    }

    static void QueryingGroupByCustomersCountry()
    {
        using (Northwind db = new())
        {
            SectionTitle("Clientes agrupados por pais");
            Write("Elija el pais por el que quiere agrupar a los clientes: ");
            string? input = ReadLine();
            if ((string.IsNullOrWhiteSpace(input)))
            {
                Fail("You did not enter part of a product");
                return;
            }

            IQueryable<Customer>? customers =
            db.Customers?
            .Where(c => c.Country == input);

            // Agrupar por país y contar la cantidad de clientes
            var groupedQuery = customers?.GroupBy(c => c.Country)
            .Select(group => new
            {
                Country = group.Key,
                CustomerCount = group.Count(),
                Customers = group.ToList()
            });

            if ((customers is null) || !customers.Any())
            {
                Fail("No products found");
                return;
            }

            foreach (var group in groupedQuery)
            {
                WriteLine($"Country: {group.Country}, Count: {group.CustomerCount}");
                foreach (var customer in group.Customers)
                {
                    WriteLine($"- {customer.CompanyName}");
                    //Info($"Querying Customer with GroupBy : {groupedQuery.ToQueryString()}");
                }
            }
        }
    }
    
    static void QueryingSelectColumnEmployees()
    {
        using (Northwind db = new())
        {
            SectionTitle("Columnas de Empleados");

            IQueryable<Employee>? employee = db.Employees;
            
            var employees = employee?
            .Select(e => new {
                e.LastName, 
                e.FirstName 
            });

            if ((employees is null) || !employees.Any())
            {
                Fail("No products found");
                return;
            }

            foreach (var e in employees)
            {
                WriteLine($"LastName: {e.LastName}, FirstName: {e.FirstName}");
                //Info($"Querying Employees with SELECT LastName, FirstName : {employees.ToQueryString()}");
            }
        }
    }

    static void QueryingAverageProducts()
    {
        using (Northwind db = new())
        {
            SectionTitle("Promedios de Productos de una categoria");
            string? input;
            int category;
            do
            {
                Write("Elija una categoria: ");
                input = ReadLine();
            } while (!int.TryParse(input, out category));
            
            IQueryable<Product>? products =
            db.Products?
            .Where(product => product.CategoryId == category);

            var groupedAvg = products?.GroupBy(p => p.Cost)
            .Select(group => new
            {
                productAverage = group.Average(p => p.Cost)
            });

            /*decimal? averageCost = products?
            .Average(product => product.Cost);*/

            if ((products is null) || !products.Any())
            {
                Fail("No products found");
                return;
            }

            foreach(var avg in groupedAvg)
            {
                WriteLine($"Average Cost: {avg.productAverage}");
                Info($"Querying Products : {groupedAvg.ToQueryString()}");
                foreach (Product p in products)
                {
                    WriteLine($"{p.ProductId} : {p.ProductName} costs {p.Cost: $#,##0.00} and has {p.CategoryId} in stock");
                    //Info($"Querying Products : {products.ToQueryString()}");
                }
            }
        }
    }
    
    static void QueryingCountProducts()
    {
        using (Northwind db = new())
        {
            SectionTitle("Conteos de Productos de una categoria");
            string? input;
            int category;
            do
            {
                Write("Elija una categoria: ");
                input = ReadLine();
            } while (!int.TryParse(input, out category));
            
            IQueryable<Product>? products =
            db.Products?
            .Where(product => product.CategoryId == category);

            var groupedCount = products?.GroupBy(p => p.CategoryId)
            .Select(group => new
            {
                productCount = group.Count()
            });

            if ((products is null) || !products.Any())
            {
                Fail("No products found");
                return;
            }

            foreach(var c in groupedCount)
            {
                WriteLine($"count Cost: {c.productCount}");
                Info($"Querying Products : {groupedCount.ToQueryString()}");
                foreach (Product p in products)
                {
                    WriteLine($"{p.ProductId} : {p.ProductName} costs {p.Cost: $#,##0.00} and has {p.CategoryId} in stock");
                    //Info($"Querying Products : {products.ToQueryString()}");
                }
            }
        }
    }

    static void QueryingProductsSuppliersCategory()
    {
        using (Northwind db = new())
        {
            SectionTitle("Products con su categoria y proveedor");
            string? input;
            int stock;
            do
            {
                Write("Enter a minimum dfor units in STOCK: ");
                input = ReadLine();
            } while (!int.TryParse(input, out stock));

            IQueryable<Product>? products =
            db.Products?
            .Include(c => c.Category)
            .Include(s => s.Supplier);

            if ((products is null) || !products.Any())
            {
                Fail("No categories found");
                return;
            }

            foreach (Product p in  products)
            {
                WriteLine($"Category: {p.Category?.CategoryName}, Product: {p.ProductName}, Proveedor: {p.Supplier?.CompanyName} products WITH a minimum of {stock}");
                Info($"Querying Products : {products.ToQueryString()}");
            }
        }
    }
    
    static void QueryingProductsSuppliersCategorySpecific()
    {
        using (Northwind db = new())
        {
            SectionTitle("Products con su categoria y proveedor");
            string? input;
            int stock;
            do
            {
                Write("Enter a minimum dfor units in STOCK: ");
                input = ReadLine();
            } while (!int.TryParse(input, out stock));

            IQueryable<Product>? products =
            db.Products?
            .Include(c => c.Category)
            .Include(s => s.Supplier);

            var product = products?
            .Select(p => new
            {
                categoryName = p.Category!.CategoryName,
                productName = p.ProductName,
                supplierName = p.Supplier!.CompanyName
            });

            if ((products is null) || !products.Any())
            {
                Fail("No categories found");
                return;
            }

            foreach (var p in  product)
            {
                WriteLine($"Category: {p.categoryName}, Product: {p.productName}, Proveedor: {p.supplierName} products WITH a minimum of {stock}");
                Info($"Querying Products : {products.ToQueryString()}");
            }
        }
    }
}