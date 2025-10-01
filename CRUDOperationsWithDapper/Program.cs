using CRUDOperationsWithDapper;
using Microsoft.Data.SqlClient;

SqlConnection connection =
    new SqlConnection("server = AHMED;database=Northwind;trusted_connection=true;trustservercertificate=true;");

var manger = new ProductManger();

//Create:-
var newProdect = new Product
{
    ProductName = "IPhone",
    SupplierID = 1,
    CategoryID = 1,
    QuantityPerUnit = "1 unit",
    UnitPrice = 18.0000M,
    UnitsInStock = 39,
    UnitsOnOrder = 0,
    ReorderLevel = 10,
};
manger.AddProduct(newProdect);
Console.WriteLine("Product Added Successfully");


//Delete:-
manger.DeleteProduct(91);
Console.WriteLine("Product Deleted Successfully");


//Update:-
var updatedProduct = new Product
{
    ProductID = 1,
    ProductName = "IPhone",
    SupplierID = 1,
    CategoryID = 1,
    QuantityPerUnit = "1 unit",
    UnitPrice = 18.0000M,
    UnitsInStock = 39,
    UnitsOnOrder = 0,
    ReorderLevel = 10,
};
manger.UpdateProduct(updatedProduct);
Console.WriteLine("Product Updated Successfully");


//GetById: -
var result = manger.GetProductById(1);
Console.WriteLine($"{result.ProductID} --> {result.ProductName} --> {result.UnitPrice}");


//GetAll: -
var resultAllProducts = manger.GetAllProducts();
foreach (var item in resultAllProducts)
{
    Console.WriteLine($"{item.ProductID} --> {item.ProductName} --> {item.UnitPrice}");
}

