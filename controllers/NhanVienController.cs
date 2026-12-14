using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using System.Collections;
//using be_webapi.Models;

namespace be_webapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NhanVienController : ControllerBase
    {
        public static List<NhanVienDTO> lstNhanVien = new List<NhanVienDTO>()
        {
            new NhanVienDTO
            {
                Id = 1,
                Name = "Nguyen Van A",
                Email = "nguyenvana@example.com",
                Phone = "0123456789"
            },
            new NhanVienDTO
            {
                Id = 2,
                Name = "Nguyen Van B",
                Email = "nguyenvanb@example.com",
                Phone = "0987654321"
            }
        };


        public NhanVienController()
        {
        }

        [HttpGet("get-all")]
        public async Task<IActionResult> GetAll()
        {
            return Ok(lstNhanVien);
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] NhanVienDTO nhanVien)
        {
            NhanVienDTO nv = lstNhanVien.SingleOrDefault(x => x.Id == nhanVien.Id);
            if (nv != null)
            {
                // return StatusCode(400, new { message = "Nhân viên đã tồn tại" });
                return BadRequest(new { message = "Nhân viên đã tồn tại" });
            }
            lstNhanVien.Add(nhanVien);
            return StatusCode(200, new { message = "Tạo nhân viên thành công", content = lstNhanVien });
        }

        [HttpGet("get-by-id/{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            NhanVienDTO nv = lstNhanVien.SingleOrDefault(x => x.Id == id);
            if (nv != null)
            {
                return Ok(nv);
            }
            return StatusCode(404, new { message = "Không tìm thấy nhân viên" });
            // return NotFound(new { message = "Nhân viên không tồn tại" });
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] NhanVienDTO nvUpdate)
        {
            NhanVienDTO nv = lstNhanVien.SingleOrDefault(x => x.Id == id);
            if (nv == null)
            {
                return StatusCode(404, new { message = "Không tìm thấy nhân viên" });
            }
            nv.Name = nvUpdate.Name;
            nv.Email = nvUpdate.Email;
            nv.Phone = nvUpdate.Phone;
            return StatusCode(200, new { message = "Cập nhật nhân viên thành công", input = nvUpdate, output = lstNhanVien });
        }

        [HttpPost("update")]
        public async Task<IActionResult> Update([FromBody] NhanVienDTO nvUpdate)
        {
            NhanVienDTO? nv = lstNhanVien.SingleOrDefault(x => x.Id == nvUpdate.Id);
            if (nv == null)
            {
                return StatusCode(404, new { message = "Không tìm thấy nhân viên" });
            }
            nv.Name = nvUpdate.Name;
            nv.Email = nvUpdate.Email;
            nv.Phone = nvUpdate.Phone;
            return StatusCode(200, new { message = "Cập nhật nhân viên thành công", input = nvUpdate, output = lstNhanVien });
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string keyword, [FromQuery] string? field)
        {
            IEnumerable<NhanVienDTO> lstResult = lstNhanVien.Where(nv => nv.Name.Contains(keyword));
            if (lstResult.Count() > 0)
            {
                return Ok(new { message = "Kết quả tìm kiếm", content = lstResult });
            }
            return StatusCode(404, new { message = $"Không tìm thấy nhân viên có tên {keyword}" });
        }


        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            NhanVienDTO? nv = lstNhanVien.SingleOrDefault(x => x.Id == id);
            if (nv == null)
            {
                return StatusCode(404, new { message = "Không tìm thấy nhân viên" });
            }
            //xoá nhân viên
            lstNhanVien.Remove(nv);
            return StatusCode(200, new { message = "Xóa nhân viên thành công", output = lstNhanVien });
        }
        //Resquest: là dữ liệu gửi từ client lên server (thường là body hoặc query)
        //Response: là dữ liệu server trả về cho client (thường là status code + body)
        [HttpGet("Custom")]
        public async Task<IActionResult> Custom()
        {
            
            return Ok(new { message = "Custom endpoint", content = lstNhanVien });
        }

        
        


    }
}


/*
    STATUS CODE THƯỜNG DÙNG
    200: successful, thành công cho bất kì nghiệp vụ nào
    400: bad request, yêu cầu không hợp lệ (sai định dạng tham số ...)
    404: not found, không tìm thấy tài nguyên (có thể do id sai, hoặc where không thấy)
    401: unauthorized, không có quyền truy cập (chưa đăng nhập hoặc token không hợp lệ)
    403: forbidden, bị cấm truy cập (đã đăng nhập nhưng không có quyền) 
    500: internal server error, lỗi phía server (thường do exception không được xử lý)
    -----------------------
    lỗi phụ
    409: conflict, xung đột (thường do dữ liệu đã tồn tại hoặc vi phạm ràng buộc)
    422: unprocessable entity, yêu cầu hợp lệ nhưng không thể xử lý (thường do dữ liệu không thỏa mãn ràng buộc nghiệp vụ)




*/