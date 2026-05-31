using BusinessObjects;
using Microsoft.AspNetCore.Mvc;
using Repositories;
using System.Collections.Generic;

namespace ProjectManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private IProductRepository repository = new ProductRepository();

        // 1. GET: api/Products (Lấy toàn bộ danh sách sản phẩm)
        [HttpGet]
        public ActionResult<IEnumerable<Product>> GetProducts() => repository.GetProducts();

        // 2. GET: api/Products/id (Tìm sản phẩm theo ID)
        [HttpGet("{id}")]
        public ActionResult<Product> GetProductById(int id)
        {
            var p = repository.GetProductById(id);
            if (p == null)
            {
                return NotFound();
            }
            return p;
        }

        // 3. POST: api/Products (Thêm mới một sản phẩm)
        [HttpPost]
        public IActionResult PostProduct(Product p)
        {
            repository.SaveProduct(p);
            return NoContent();
        }

        // 4. PUT: api/Products/id (Cập nhật sản phẩm)
        [HttpPut("{id}")]
        public IActionResult UpdateProduct(int id, Product p)
        {
            var pTmp = repository.GetProductById(id);
            if (pTmp == null)
            {
                return NotFound();
            }
            repository.UpdateProduct(p);
            return NoContent();
        }

        // 5. DELETE: api/Products/id (Xóa sản phẩm)
        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            var p = repository.GetProductById(id);
            if (p == null)
            {
                return NotFound();
            }
            repository.DeleteProduct(p);
            return NoContent();
        }
    }
}