using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using BTTH_05.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using System;
using Microsoft.AspNetCore.Http;

namespace BTTH_05.Controllers
{
    public class DiemsController : Controller
    {
        private readonly QuanLySinhVienDContext _context;

        public DiemsController(QuanLySinhVienDContext context)
        {
            _context = context;
        }

        // 1. DANH SÁCH LỘ TRÌNH ĐIỂM
        public async Task<IActionResult> Index()
        {
            // Kiểm tra bảo mật nếu chưa đăng nhập thì chặn điều hướng luôn
            if (HttpContext.Session.GetString("UserSession") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Bốc thẳng từ bảng Student vì điểm đã nằm trong này rồi
            var students = await _context.Students.AsNoTracking().ToListAsync();
            return View(students);
        }

        // 2. CHỈNH SỬA THÔNG TIN & ĐIỂM
        public async Task<IActionResult> Edit(long id)
        {
            if (HttpContext.Session.GetString("UserSession") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound();

            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long MaSV, string HoTen, string LopHoc, int? NamThu, string TrangThai, double? GpaNam1, double? GpaNam2, double? GpaNam3, double? GpaNam4)
        {
            if (HttpContext.Session.GetString("UserSession") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Tìm sinh viên trong DB dựa trên MaSV từ form gửi lên
            var student = await _context.Students.FindAsync(MaSV);
            if (student == null) return NotFound();

            try
            {
                // Cập nhật thông tin cá nhân chuẩn xác theo lựa chọn từ Form
                student.HoTen = HoTen;
                student.LopHoc = LopHoc;
                student.NamThu = NamThu;
                student.TrangThai = TrangThai; // Nhận chuẩn chữ "Đang học" để loại bỏ khỏi danh sách Sắp tốt nghiệp

                // Cập nhật điểm các năm
                student.GpaNam1 = GpaNam1;
                student.GpaNam2 = GpaNam2;
                student.GpaNam3 = GpaNam3;
                student.GpaNam4 = GpaNam4;

                // Tính toán lại GPA tích lũy
                double tong = 0; int count = 0;
                if (GpaNam1.HasValue && GpaNam1 > 0) { tong += GpaNam1.Value; count++; }
                if (GpaNam2.HasValue && GpaNam2 > 0) { tong += GpaNam2.Value; count++; }
                if (GpaNam3.HasValue && GpaNam3 > 0) { tong += GpaNam3.Value; count++; }
                if (GpaNam4.HasValue && GpaNam4 > 0) { tong += GpaNam4.Value; count++; }

                student.GpaTuNhap = count > 0 ? Math.Round(tong / count, 2) : 0;

                _context.Update(student);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Cập nhật dữ liệu thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi khi lưu: " + ex.Message);
                return View(student);
            }
        }

        // 3. XỬ LÝ XÓA SẠCH DỮ LIỆU SINH VIÊN (Nhận từ nút Xóa ngoài Index giao diện)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            // Kiểm tra bảo mật Session
            if (HttpContext.Session.GetString("UserSession") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Tìm kiếm sinh viên theo MaSV (kiểu dữ liệu long)
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                // Xóa sạch hoàn toàn bản ghi sinh viên khỏi hệ thống
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
            }

            // Trở về trang danh sách quản lý điểm
            return RedirectToAction(nameof(Index));
        }

        // 4. RESET ĐIỂM (Xóa trắng điểm về null nếu cần dùng)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetDiem(long id)
        {
            if (HttpContext.Session.GetString("UserSession") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                student.GpaNam1 = null;
                student.GpaNam2 = null;
                student.GpaNam3 = null;
                student.GpaNam4 = null;
                student.GpaTuNhap = 0;
                _context.Update(student);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
