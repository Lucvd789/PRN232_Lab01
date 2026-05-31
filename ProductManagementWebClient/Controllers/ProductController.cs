using BusinessObjects;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;

namespace ProductManagementWebClient.Controllers
{
    public class ProductController : Controller
    {
        private readonly HttpClient client = null;
        private string ProductApiUrl = "";

        public ProductController()
        {
            client = new HttpClient();
            var contentType = new MediaTypeWithQualityHeaderValue("application/json");
            client.DefaultRequestHeaders.Accept.Add(contentType);
            // LƯU Ý: Hãy đổi số Port (53633) này thành đúng số Port mà dự án API của bạn đang chạy nhé
            ProductApiUrl = "http://localhost:5203/api/products";
        }

        // GET: Product
        public async Task<IActionResult> Index()
        {
            HttpResponseMessage response = await client.GetAsync(ProductApiUrl);
            string strData = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            List<Product> listProducts = JsonSerializer.Deserialize<List<Product>>(strData, options);
            return View(listProducts);
        }

        // 1. CHỨC NĂNG CREATE (THÊM MỚI)
        // Hàm này để mở giao diện trống cho người dùng nhập
        public ActionResult Create()
        {
            return View();
        }

        // Hàm này đón dữ liệu người dùng ấn nút gửi và bắn sang API
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product p)
        {
            if (ModelState.IsValid)
            {
                // Sử dụng PostAsJsonAsync để gửi object Product sang API Backend
                HttpResponseMessage response = await client.PostAsJsonAsync(ProductApiUrl, p);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Index)); // Thành công thì quay về trang danh sách
                }
            }
            return View(p);
        }

        // 2. CHỨC NĂNG EDIT (SỬA)
        // Hàm này lấy thông tin cũ của sản phẩm lên giao diện để người dùng sửa
        public async Task<IActionResult> Edit(int id)
        {
            HttpResponseMessage response = await client.GetAsync($"{ProductApiUrl}/{id}");
            if (!response.IsSuccessStatusCode) return NotFound();

            string strData = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            Product p = JsonSerializer.Deserialize<Product>(strData, options);
            return View(p);
        }

        // Hàm này đón dữ liệu đã sửa và bắn sang API bằng HttpPut
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product p)
        {
            if (ModelState.IsValid)
            {
                HttpResponseMessage response = await client.PutAsJsonAsync($"{ProductApiUrl}/{id}", p);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Index));
                }
            }
            return View(p);
        }

        // 3. CHỨC NĂNG DELETE (XÓA)
        // Hàm này để hiển thị trang xác nhận xóa sản phẩm
        public async Task<IActionResult> Delete(int id)
        {
            HttpResponseMessage response = await client.GetAsync($"{ProductApiUrl}/{id}");
            if (!response.IsSuccessStatusCode) return NotFound();

            string strData = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            Product p = JsonSerializer.Deserialize<Product>(strData, options);
            return View(p);
        }

        // Hàm này thực hiện lệnh xóa thật sự khi người dùng bấm nút "Xác nhận xóa"
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            HttpResponseMessage response = await client.DeleteAsync($"{ProductApiUrl}/{id}");
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }
            return RedirectToAction(nameof(Index));
        }
    }
}