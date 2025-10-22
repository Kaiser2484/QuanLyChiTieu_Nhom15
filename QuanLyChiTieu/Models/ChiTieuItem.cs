using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyChiTieu.Models
{
    public class ChiTieuItem
    {
        public int Id { get; set; }
        public string Ten { get; set; }           // mô tả
        public decimal SoTien { get; set; }      // số tiền
        public DateTime Ngay { get; set; }       // ngày chi tiêu
        public string GhiChu { get; set; }       // ghi chú (optional)
    }
}
