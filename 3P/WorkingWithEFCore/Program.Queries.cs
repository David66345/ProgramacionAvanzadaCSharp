using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking; // CollectionEntry
using NorthwindSQLiteEntity;
using NorthwindDataContext;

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

            IQueryable<Employee>? employee = db.Employees?
            .Where(e => e.Title == "Sales Representative");
            
            var employees = employee?
            .Select(e => new {
                e.LastName, 
                e.FirstName,
                e.Title 
            });

            if ((employees is null) || !employees.Any())
            {
                Fail("No products found");
                return;
            }

            foreach (var e in employees)
            {
                WriteLine($"FirstName: {e.FirstName}, LastName: {e.LastName}, Title: {e.Title}");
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

    /*static void QueryingGroupByCustomersOrders()
    {
        using (Northwind db = new())
        {
            SectionTitle("Clientes agrupados por pais");

            int year = 1997;

            IQueryable<Customer>? customers =
            db.Customers?
            .Include(c => c.Orders!.Where(o => o.OrderDate == OrderDa));

            if ((customers is null) || !customers.Any())
            {
                Fail("No products found");
                return;
            }

            foreach (Customer c in customers)
            {
                WriteLine($"Customers: {c.CompanyName}, Order: 1997");
            }
        }
    }*/

    static void QueryingProductsPrice()
    {
        using (Northwind db = new())
        {
            SectionTitle("Products that cost more than a price, highest at top");
            
            IQueryable<Product>? products =
            db.Products?
            .OrderByDescending(product => product.Cost);

            if ((products is null) || !products.Any())
            {
                Fail("No products found");
                return;
            }
            foreach (Product product in products)
            {
                WriteLine($"{product.ProductName}, Price: {product.Cost: $#,##0.00}");
                //Info($"Querying Products : {products.ToQueryString()}");
            }
        }
    }

    /*static void QueryingProductsOrderDetails()
    {
        using (Northwind db = new())
        {
            SectionTitle("Conteos de Productos de una categoria");
        
            IQueryable<OrderDetail>? orderDetails =
            db.OrderDetails?
            .OrderByDescending(o => o.ProductId);

            var orderIdCount = orderDetails?.GroupBy(p => p.ProductId)
            .Select(group => new
            {
                orderProductIdCount = group.Count()
            });

            if ((orderDetails is null) || !orderDetails.Any())
            {
                Fail("No products found");
                return;
            }

            int orderCount = orderDetails?.Count(o => o.OrderId);

            foreach(var c in orderIdCount)
            {
                WriteLine($"count Cost: {c.productCount}");
                //Info($"Querying Products : {groupedCount.ToQueryString()}");
                foreach (Product p in products)
                {
                    WriteLine($"{p.ProductId} : {p.ProductName} costs {p.Cost: $#,##0.00} and has {p.CategoryId} in stock");
                    //Info($"Querying Products : {products.ToQueryString()}");
                }
            }
        }
    }*/

    static void QueryingSuppliersContact()
    {
        using (Northwind db = new())
        {
            SectionTitle("Products that cost more than a price, highest at top");
            
            IQueryable<Supplier>? suppliers =
            db.Suppliers?
            .OrderByDescending(s => s.ContactTitle);

            if ((suppliers is null) || !suppliers.Any())
            {
                Fail("No products found");
                return;
            }
            foreach (Supplier supplier in suppliers)
            {
                WriteLine($"{supplier.ContactName}, Contact: {supplier.ContactTitle}");
                //Info($"Querying Products : {products.ToQueryString()}");
            }
        }
    }

    /*static void QueryingCustomersMostOrders()
    {
        using (Northwind db = new())
        {
            SectionTitle("Clientes agrupados por pais");

            IQueryable<Customer>? customers =
            db.Customers?
            .Include(o => o.Orders);

            // Agrupar por país y contar la cantidad de clientes
            var groupedQuery = customers?.GroupBy(c => c.CustomerId)
            .Select(group => new
            {
                OrderCount = group.Count(),
            });

            if ((customers is null) || !customers.Any())
            {
                Fail("No products found");
                return;
            }

            foreach (var group in groupedQuery)
            {
                WriteLine($"Count: {group.OrderCount}");
            }
        }
    }*/

    static void QueryingProductsOrder()
    {
        using (Northwind db = new())
        {
            SectionTitle("Promedios de Productos de una categoria");
            
            IQueryable<OrderDetail>? orderDetails =
            db.OrderDetails;

            var groupedSum = orderDetails?.GroupBy(p => p.Quantity)
            .Select(group => new
            {
                productSuma = group.Sum(p => p.Quantity)
            });

            /*decimal? averageCost = products?
            .Average(product => product.Cost);*/

            if ((orderDetails is null) || !orderDetails.Any())
            {
                Fail("No products found");
                return;
            }

            foreach(var sum in groupedSum)
            {
                WriteLine($"{sum} Sum Cost: {sum.productSuma}");
                //Info($"Querying Products : {groupedAvg.ToQueryString()}");
                
            }
        }
    }
    
    static Product QueryingProductsSpecific()
    {
        using (Northwind db = new())
        {
            SectionTitle("Product");
            string? input;
            int productId;
            do
            {
                Write("Enter the product ID: ");
                input = ReadLine();
            } while (!int.TryParse(input, out productId));

            Product? products = db.Products!.FirstOrDefault(product => product.ProductId == productId);

            if ((products is null))
            {
                Fail("No products found");
                return null;
            }

            return products;
        }
    }
}