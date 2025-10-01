using Dapper;
using Microsoft.Data.SqlClient;

namespace CRUDOperationsWithDapper
{
    public class ProductManger : IManger<Product>
    {
        SqlConnection connection =
             new SqlConnection("server = AHMED;database=Northwind;trusted_connection=true;trustservercertificate=true;");

        public int AddProduct(Product entity)
        {
            //return connection.Execute("Insert into Products" +
            //    "(ProductName,SupplierID,CategoryID,QuantityPerUnit,UnitPrice,UnitsInStock,UnitsOnOrder,ReorderLevel,Discontinued)" +
            //    "values(@ProductName,@SupplierID,@CategoryID,@QuantityPerUnit,@UnitPrice,@UnitsInStock,@UnitsOnOrder,@ReorderLevel,@Discontinued)", entity);

            //or we can write it in one line:-
            return connection.Execute("Insert into Products values(@ProductName,@SupplierID,@CategoryID,@QuantityPerUnit,@UnitPrice,@UnitsInStock,@UnitsOnOrder,@ReorderLevel,@Discontinued)" ,entity);

        }

        public int DeleteProduct(int id)
        {
            return connection.Execute("DeleteProductByID" , new { @ProductId = id});
        }

        public IEnumerable<Product> GetAllProducts()
        {
            return connection.Query<Product>("select * from Products");
        }

        public Product GetProductById(int id)
        {
            return connection.QuerySingleOrDefault<Product>("select * from Products where ProductId = @ProductId", new { ProductId = id }) ?? new Product();
        }

        public int UpdateProduct(Product entity)
        {
            return connection.Execute("PrdsUpdateProductCommand", entity);
        }
    }
}
