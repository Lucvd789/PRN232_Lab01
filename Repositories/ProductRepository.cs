using BusinessObjects;
using DataAccess;
using System.Collections.Generic;

namespace Repositories
{
    public class ProductRepository : IProductRepository
    {
        public void DeleteProduct(Product p) => ProductDAO.DeleteProduct(p);

        public Product GetProductById(int id) => ProductDAO.FindProductById(id);

        public void SaveProduct(Product p) => ProductDAO.SaveProduct(p);

        public void UpdateProduct(Product p) => ProductDAO.UpdateProduct(p);

        public List<Category> GetCategories() => CategoryDAO.GetCategories();

        public List<Product> GetProducts() => ProductDAO.GetProducts();
    }
}