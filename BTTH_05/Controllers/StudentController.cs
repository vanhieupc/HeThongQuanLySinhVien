using Microsoft.AspNetCore.Mvc;
using BTTH_05.Models;
using BTTH_05.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace BTTH_05.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentService _studentService;
        private readonly IDiemService _diemService;
        private const int PageSize = 6;

        public StudentController(IStudentService studentService, IDiemService diemService)
        {
            _studentService = studentService;
            _diemService = diemService;
        }

        // 1. Danh sách sinh viên - Index (Đã đồng bộ biến searchName để tìm cả MSSV)
        public IActionResult Index(int page = 1, string searchName = "", string searchMajor = "")
        {
            // Bảo mật: Chặn gõ URL trực tiếp nếu chưa đăng nhập
            if (HttpContext.Session.GetString("UserSession") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Gửi từ khóa searchName (bây giờ chứa cả Tên hoặc MSSV) vào Service để xử lý lọc
            var allFilteredStudents = _studentService.SearchStudents(searchName, searchMajor);
            var fullList = _studentService.GetAllStudents();

            // Thống kê Header - CHỈ ĐẾM những người thực sự mang trạng thái "Sắp tốt nghiệp"
            ViewBag.TotalStudents = fullList.Count;
            ViewBag.Year4Students = fullList.Count(s => s.TrangThai == "Sắp tốt nghiệp");
            ViewBag.ActiveStudents = fullList.Count(s => s.TrangThai == "Đang học");
            ViewBag.BaoLuuStudents = fullList.Count(s => s.TrangThai == "Bảo lưu");
            ViewBag.NghiHocStudents = fullList.Count(s => s.TrangThai == "Nghỉ học");

            var totalItems = allFilteredStudents.Count;
            var totalPages = (int)Math.Ceiling((double)totalItems / PageSize);

            if (page < 1) page = 1;
            if (totalPages > 0 && page > totalPages) page = totalPages;

            var pagedStudents = allFilteredStudents
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            var viewModel = new StudentListViewModel
            {
                Students = pagedStudents,
                CurrentPage = page,
                TotalPages = totalPages,
                PageSize = PageSize,
                SearchName = searchName,
                SearchMajor = searchMajor
            };

            return View(viewModel);
        }

        // 2. Danh sách sắp tốt nghiệp - CHỈ LẤY đúng người mang trạng thái "Sắp tốt nghiệp"
        public async Task<IActionResult> SapTotNghiep()
        {
            // Bảo mật: Chặn gõ URL trực tiếp nếu chưa đăng nhập
            if (HttpContext.Session.GetString("UserSession") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Lấy toàn bộ SV từ Service
            var fullList = _studentService.GetAllStudents();

            // Chỉ lọc những ai có chữ trạng thái là "Sắp tốt nghiệp"
            var listSapTotNghiep = fullList
                .Where(s => s.TrangThai == "Sắp tốt nghiệp")
                .OrderByDescending(s => s.GpaTuNhap)
                .ToList();

            return View(listSapTotNghiep);
        }

        // 3. Thêm mới sinh viên
        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("UserSession") == null)
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("MaSV,HoTen,Email,Sdt,TrangThai,MaCN,NamThu,NamHoc,LopHoc,NgaySinh,TenCN_TuNhap,TenMonHoc,GpaTuNhap,NganhHoc")] Student student)
        {
            if (HttpContext.Session.GetString("UserSession") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                _studentService.AddStudent(student);
                TempData["SuccessMessage"] = $"Thêm thành công sinh viên: {student.HoTen}";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi khi thêm: " + ex.Message);
                return View(student);
            }
        }

        // 4. Chi tiết sinh viên
        public async Task<IActionResult> Details(long id)
        {
            if (HttpContext.Session.GetString("UserSession") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var student = _studentService.GetStudentById(id);
            if (student == null) return NotFound();

            var allDiems = await _diemService.GetAllDiemsAsync();
            var diemList = allDiems.Where(d => d.MaSV == id).ToList();

            ViewBag.BangDiem = diemList;

            // Tính toán GPA hiển thị trong Details
            if (student.GpaTuNhap.HasValue && student.GpaTuNhap > 0)
            {
                ViewBag.GPATichLuy = student.GpaTuNhap.Value;
            }
            else
            {
                ViewBag.GPATichLuy = diemList.Any() ? Math.Round(diemList.Average(d => d.DiemTrungBinh ?? 0), 2) : 0;
            }

            return View(student);
        }

        // 5. Chỉnh sửa thông tin
        public IActionResult Edit(long id)
        {
            if (HttpContext.Session.GetString("UserSession") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var student = _studentService.GetStudentById(id);
            if (student == null) return NotFound();
            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(long id, [Bind("MaSV,HoTen,Email,Sdt,TrangThai,MaCN,NamThu,NamHoc,LopHoc,NgaySinh,TenCN_TuNhap,TenMonHoc,GpaTuNhap,NganhHoc")] Student student)
        {
            if (HttpContext.Session.GetString("UserSession") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (id != student.MaSV) return NotFound();

            try
            {
                // BƯỚC CỨU ĐIỂM: Lấy dữ liệu gốc hiện tại của sinh viên từ Database lên (để hứng điểm cũ)
                var existStudent = _studentService.GetStudentById(id);
                if (existStudent == null) return NotFound();

                // CHỈ CẬP NHẬT các thông tin cá nhân thay đổi từ Form hồ sơ gửi lên
                existStudent.HoTen = student.HoTen;
                existStudent.Email = student.Email;
                existStudent.Sdt = student.Sdt;
                existStudent.TrangThai = student.TrangThai; // Chuyển trạng thái mượt mà
                existStudent.MaCN = student.MaCN;
                existStudent.NamThu = student.NamThu;
                existStudent.NamHoc = student.NamHoc;
                existStudent.LopHoc = student.LopHoc;
                existStudent.NgaySinh = student.NgaySinh;
                existStudent.TenCN_TuNhap = student.TenCN_TuNhap;
                existStudent.TenMonHoc = student.TenMonHoc;
                existStudent.NganhHoc = student.NganhHoc;

                // LOGIC KIỂM TRA ĐIỂM SỐ ĐỂ XỬ LÝ GPA TỔNG HỢP LÝ
                // Check xem đối tượng gốc từ DB lấy lên có thực sự tồn tại điểm của năm học nào không
                bool hasScoreYear1 = existStudent.GpaNam1.HasValue && existStudent.GpaNam1 > 0;
                bool hasScoreYear2 = existStudent.GpaNam2.HasValue && existStudent.GpaNam2 > 0;
                bool hasScoreYear3 = existStudent.GpaNam3.HasValue && existStudent.GpaNam3 > 0;
                bool hasScoreYear4 = existStudent.GpaNam4.HasValue && existStudent.GpaNam4 > 0;

                if (!hasScoreYear1 && !hasScoreYear2 && !hasScoreYear3 && !hasScoreYear4)
                {
                    // Nếu TẤT CẢ các năm đều rỗng hoặc bằng 0 -> Ép GPA tổng biến mất luôn (về 0 hoặc null)
                    existStudent.GpaTuNhap = 0;
                }
                else
                {
                    // Nếu sinh viên có điểm lưu trữ -> Giữ nguyên trị số GPA tích lũy từ Form
                    existStudent.GpaTuNhap = student.GpaTuNhap;
                }

                // Điểm các năm cũ (existStudent.GpaNam1 -> GpaNam4) không bị đụng tới nên bảo toàn 100%

                // Gọi Service cập nhật lại thực thể gốc đã sửa đổi thông tin ổn định
                _studentService.UpdateStudent(existStudent);

                TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi cập nhật: " + ex.Message);
                return View(student);
            }
        }

        // 6. Xóa sinh viên
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(long id)
        {
            if (HttpContext.Session.GetString("UserSession") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var student = _studentService.GetStudentById(id);
            if (student == null) return NotFound();

            try
            {
                _studentService.DeleteStudent(id);
                TempData["SuccessMessage"] = $"Đã xóa sinh viên: {student.HoTen}";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Không thể xóa: " + ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
