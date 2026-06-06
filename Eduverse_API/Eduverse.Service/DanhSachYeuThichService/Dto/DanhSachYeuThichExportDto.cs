using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eduverse.Service.DanhSachYeuThichService.Dto
{
    public class DanhSachYeuThichExportDto
    {
        [DisplayName("Người dùng")]
        public string TenNguoiDung { get; set; }

        [DisplayName("Khóa học")]
        public string TenKhoaHoc { get; set; }

        [DisplayName("Ngày yêu thích")]
        public string CreatedDate { get; set; }
    }
}
