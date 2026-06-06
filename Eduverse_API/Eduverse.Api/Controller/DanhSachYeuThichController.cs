using Eduverse.IService.DanhSachYeuThichService;
using Eduverse.Service.DanhSachYeuThichService.Request;
using Hinet.Api.Dto;
using Microsoft.AspNetCore.Mvc;

namespace Eduverse.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DanhSachYeuThichController : ControllerBase
    {
        private readonly IDanhSachYeuThichService _service;

        public DanhSachYeuThichController(IDanhSachYeuThichService service)
        {
            _service = service;
        }

        [HttpGet("get-data")]
        public async Task<DataResponse<object>> GetData([FromQuery] DanhSachYeuThichSearch search)
        {
            try
            {
                var result = await _service.GetData(search);
                return DataResponse<object>.Success(result);
            }
            catch (Exception ex)
            {
                return DataResponse<object>.False(ex.Message);
            }
        }

        [HttpPost("them")]
        public async Task<DataResponse<object>> ThemYeuThich(Guid userId, Guid khoaHocId)
        {
            try
            {
                var result = await _service.ThemYeuThich(userId, khoaHocId);
                if (result == null)
                    return DataResponse<object>.False("Yêu thích đã tồn tại.");
                return DataResponse<object>.Success(result);
            }
            catch (Exception ex)
            {
                return DataResponse<object>.False(ex.Message);
            }
        }

        [HttpDelete("xoa-theo-id/{id}")]
        public async Task<DataResponse<object>> XoaTheoId(Guid id)
        {
            try
            {
                var result = await _service.XoaYeuThich(id);
                if (result == null)
                    return DataResponse<object>.False("Không tìm thấy yêu thích cần xóa.");
                return DataResponse<object>.Success(result);
            }
            catch (Exception ex)
            {
                return DataResponse<object>.False(ex.Message);
            }
        }

        [HttpDelete("xoa-theo-user-khoahoc")]
        public async Task<DataResponse<object>> XoaTheoUserVaKhoaHoc(Guid userId, Guid khoaHocId)
        {
            try
            {
                var result = await _service.XoaYeuThich(userId, khoaHocId);
                if (result == null)
                    return DataResponse<object>.False("Không tìm thấy yêu thích cần xóa.");
                return DataResponse<object>.Success(result);
            }
            catch (Exception ex)
            {
                return DataResponse<object>.False(ex.Message);
            }
        }
    }
}