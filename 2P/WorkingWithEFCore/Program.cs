using WorkingWithEFCore;
Northwind db = new();
WriteLine($"Provider: {db.Database.ProviderName}");

//QueryingCategories();

//FilteredInclude();

//QueryingProducts();

//QueryingWithLike();

//GetRandomProduct();

//QueryingCustomersCountry();

//QueryingGroupByCustomersCountry();

//QueryingSelectColumnEmployees();

//QueryingAverageProducts();

//QueryingCountProducts();

QueryingProductsSuppliersCategory();

QueryingProductsSuppliersCategorySpecific();