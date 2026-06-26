using Microsoft.AspNetCore.Mvc;
using BTTH_05.Models;
using System.Linq;
using System;
using Microsoft.AspNetCore.Http; // Đảm bảo có thư viện này để dùng HttpContext.Session

namespace BTTH_05.Controllers
{
    public class AccountController : Controller
    {
        private readonly QuanLySinhVienDContext _context;

        public AccountController(QuanLySinhVienDContext context)
        {
            _context = context;
        }

        // 1. Hàm hiển thị giao diện đăng nhập
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // 2. Xử lý logic kiểm tra tài khoản khi Đăng nhập
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model)
        {
            // Nếu để trống ô, hệ thống tự động bắn lỗi đỏ tại giao diện
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            bool isValidUser = false;

            // KIỂM TRA CỐ ĐỊNH: Tài khoản: Admin | Mật khẩu: dnu
            if (model.Username == "Admin" && model.Password == "dnu")
            {
                isValidUser = true;
            }
            else
            {
                // Kiểm tra tài khoản trong bảng TaiKhoans của Cơ sở dữ liệu
                var account = _context.TaiKhoans.FirstOrDefault(t =>
                    t.Username == model.Username &&
                    t.Password == model.Password);

                if (account != null) isValidUser = true;
            }

            // XỬ LÝ ĐIỀU HƯỚNG KHI ĐĂNG NHẬP THÀNH CÔNG
            if (isValidUser)
            {
                // Lưu tên tài khoản vào Session để đánh dấu là đã đăng nhập thành công
                HttpContext.Session.SetString("UserSession", model.Username);
                return RedirectToAction("Index", "Home");
            }

            // Nếu nhập sai thông tin, báo lỗi tổng dưới chân form
            ModelState.AddModelError(string.Empty, "Tài khoản hoặc mật khẩu không chính xác!");
            return View(model);
        }

        // 3. Hiển thị giao diện Đăng ký tài khoản (Khi nhấn nút Đăng ký ở trang Login)
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // 4. Xử lý logic lưu tài khoản mới vào Database khi Đăng ký
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(string username, string password, string confirmPassword)
        {
            // Kiểm tra dữ liệu đầu vào xem có bị bỏ trống hay không
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError(string.Empty, "Vui lòng điền đầy đủ thông tin!");
                return View();
            }

            // Kiểm tra mật khẩu và xác nhận mật khẩu có khớp nhau không
            if (password != confirmPassword)
            {
                ModelState.AddModelError(string.Empty, "Mật khẩu xác nhận không khớp!");
                return View();
            }

            // Kiểm tra xem tên tài khoản này đã có ai đăng ký trong database chưa
            var checkExist = _context.TaiKhoans.FirstOrDefault(t => t.Username == username);
            if (checkExist != null || username == "Admin")
            {
                ModelState.AddModelError(string.Empty, "Tên tài khoản này đã tồn tại trên hệ thống!");
                return View();
            }

            try
            {
                // Khởi tạo đối tượng tài khoản mới để lưu vào CSDL
                var newAccount = new TaiKhoan
                {
                    Username = username,
                    Password = password
                };

                _context.TaiKhoans.Add(newAccount);
                _context.SaveChanges(); // Thực thi lệnh Insert dữ liệu trực tiếp vào SQL Server

                // Đăng ký thành công -> Tự động chuyển hướng quay lại trang Đăng nhập
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                // Nếu bị lỗi dính khóa chính hay thiếu trường dữ liệu bắt buộc trong CSDL, hệ thống sẽ báo lỗi tại đây
                ModelState.AddModelError(string.Empty, "Lỗi hệ thống cơ sở dữ liệu: " + ex.Message);
                return View();
            }
        }

        // 5. Hàm Đăng xuất (Đã tối ưu bảo mật chặn nút Back trình duyệt)
        [HttpGet]
        public IActionResult Logout()
        {
            // Xóa toàn bộ Session để hủy phiên làm việc
            HttpContext.Session.Clear();

            // Ra lệnh xóa bộ nhớ đệm (Cache), ép trình duyệt phải tải mới lại trang chứ không lấy ảnh lưu tạm
            Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";

            // Đá thẳng về trang Đăng nhập của Account hệ thống
            return RedirectToAction("Login", "Account");
        }
    }
}
