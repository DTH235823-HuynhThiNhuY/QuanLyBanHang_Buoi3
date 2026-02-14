using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
namespace QuanLyBanHang.Data
{
    public class LoaiSanPham
    {
        public int ID { get; set; }
        public string TenLoai { get; set; }
        public virtual ObservableCollectionListSource<SanPham> SanPham { get; } = new();
        [Table("LoaiSanPhams")]
        public class LoaiSanPhams
        {
            public int ID { get; set; }
            public string TenLoai { get; set; }

            public ObservableCollectionListSource<SanPham> SanPham { get; set; }
        }
    }
}
