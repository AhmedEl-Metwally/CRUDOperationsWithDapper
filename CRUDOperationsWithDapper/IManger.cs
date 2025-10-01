
namespace CRUDOperationsWithDapper
{
    public interface IManger<T>
    {
        //GetAll
        IEnumerable<T> GetAllProducts();
        //GetById
        T GetProductById(int id);
        //Update
        int UpdateProduct(T entity);    
        //Insert
        int AddProduct(T entity);   
        //Delete
        int DeleteProduct(int id);
    }
}
