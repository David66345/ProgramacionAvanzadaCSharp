using NorthwindSQLiteEntity;
using NorthwindDataContext;
Northwind db = new();
WriteLine($"Provider: {db.Database.ProviderName}");

//QueryingCategories();

//FilteredInclude();

//QueryingProducts();

//QueryingWithLike();

//GetRandomProduct();

//QueryingCustomersCountry();

//QueryingGroupByCustomersCountry();

//QueryingAverageProducts();

//QueryingCountProducts();

//QueryingProductsSuppliersCategory();

//QueryingProductsSuppliersCategorySpecific();

//QueryingSelectColumnEmployees();

//QueryingProductsPrice();

//QueryingSuppliersContact();

//QueryingCustomersMostOrders();

//QueryingProductsOrder();

// Using the add
/*ListProducts();
var resultAdd = AddProduct(categoryId: 6, productName: "La Pizza de Don Cangrejo", price:500M);
if(resultAdd.affected == 1)
{
    WriteLine($"Add product successful with ID: {resultAdd.productId}");
}
ListProducts(productsIdHighlight: new int[]{resultAdd.productId});

// Using update
var resultUpdate = IncreasePrductPrice(productNameStartsWith: "La ", amount: 400.20M);
if(resultUpdate.affected == 1)
{
    WriteLine($"Increase price success for ID: {resultUpdate.productId}");
}
ListProducts(productsIdHighlight: new int[]{resultUpdate.productId});*/


// Practica 1, que se entrego el lunes
//Create
Product product = new()
{
    CategoryId = 1,
    ProductName = "Cangreburguer",
    Cost = 500M,
    Stock = 72 
};

var resultAdd = AddProduct(product: product);
if(resultAdd.affected == 1)
{
    WriteLine($"Add product successful with ID: {resultAdd.productId}");
}
ListProducts(productsIdHighlight: new int[]{resultAdd.productId});

// Update

var resultUpdate = IncreasePrductPrice(product: product);
if(resultUpdate.affected == 1)
{
    WriteLine($"Increase price success for ID: {resultUpdate.productId}");
}
ListProducts(productsIdHighlight: new int[]{resultUpdate.productId});


// Yo entrega la version que esta comentada a continuacion,
// Ya que yo queria decidir que queria agregar y que queria actualizar
/*
while(true)
{
    WriteLine("1. Create");
    WriteLine("2. Update");
    WriteLine("3. Go Out");
    Write("Choose an option: ");
    string? opcion = ReadLine();
    
    switch(opcion)
    {
        case "1":
        {
            //Create
            WriteLine("Enter a new product");
            Write("Product Name : ");
            string? productName = ReadLine();

            string? costString;
            decimal cost;

            do
            {
                Write("Cost : ");
                costString = ReadLine();
            }
            while(!decimal.TryParse(costString, out cost));

            string? stockString;
            short stock;

            do
            {
                Write("Stock : ");
                stockString = ReadLine();
            }
            while(!short.TryParse(stockString, out stock));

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

            Product product = new()
            {
                CategoryId = categoryId,
                ProductName = productName,
                Cost = cost,
                Stock = stock 
            };

            var resultAdd = AddProduct(product: product);
            if(resultAdd.affected == 1)
            {
                WriteLine($"Add product successful with ID: {resultAdd.productId}");
            }
            ListProducts(productsIdHighlight: new int[]{resultAdd.productId});

            break;
        }
        case "2":
        {
            // Update

            Product products = QueryingProductsSpecific();
            var resultUpdate = IncreasePrductPrice(product: products);
            if(resultUpdate.affected == 1)
            {
                WriteLine($"Increase price success for ID: {resultUpdate.productId}");
            }
            ListProducts(productsIdHighlight: new int[]{resultUpdate.productId});

            break;
        }
        case "3":
            WriteLine("Bye Bye");
            return 0;
        default:
            WriteLine("Invalid option");
            break;
    }
}

// Using delete
/*WriteLine("About to delete all products whose name starts with Cangr");
Write("Press Enter to continue or any other key");
if(ReadKey(intercept: true).Key == ConsoleKey.Enter)
{
    int deleted = DeleteProducts(productStartsWith: "Cangr");
    WriteLine($"{deleted} products were deleted.");
}
else
{
    WriteLine("Delete was canceled");
}*/