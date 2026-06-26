using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BTTH_05.Models;
using BTTH_05.Services;
using System.Linq;

namespace BTTH_05.Controllers
{
    public class HomeController : Controller
    {
        private readonly IStudentService _studentService;
        private readonly QuanLySinhVienDContext _context;
        private readonly ILogger<HomeController> _logger;

        // Chỉ cần Inject StudentService và Context là đủ để đếm mọi thứ
        public HomeController(
            ILogger<HomeController> logger,
            IStudentService studentService,
            QuanLySinhVienDContext context)
        {
            _logger = logger;
            _studentService = studentService;
            _context = context;
        }

        public IActionResult Index()
        {
            // 1. Lấy danh sách sinh viên để tính toán "Sắp tốt nghiệp"
            var allStudents = _studentService.GetAllStudents() ?? new List<Student>();

            // 2. Đếm trực tiếp từ Database thông qua Context để tránh lỗi không khớp hàm Service

            // Thẻ 1: Tổng sinh viên
            ViewBag.TotalStudents = allStudents.Count;

            // Thẻ 2: Giảng viên (Đếm thực tế trong bảng GiangVien -> Ra 7)
            ViewBag.TotalGiangVien = _context.GiangViens.Count();

            // Thẻ 3: Môn học (Đếm thực tế trong bảng MonHoc -> Ra 11)
            ViewBag.TotalMonHoc = _context.MonHocs.Count();

            // Thẻ 4: Quản lý điểm (Đếm thực tế trong bảng Diem -> Ra 8)
            ViewBag.DiemManagement = _context.Diems.Count();

            // Thẻ 5: Sắp tốt nghiệp (Lọc sinh viên năm 4 -> Ra 3)
            ViewBag.GraduatingSoon = allStudents.Count(s => s.NamThu == 4);

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
