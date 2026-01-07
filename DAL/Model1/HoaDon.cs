namespace DAL.Model1
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("HoaDon")]
    public partial class HoaDon
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public HoaDon()
        {
            ChiTietHoaDons = new HashSet<ChiTietHoaDon>();
        }

        [Key]
        [StringLength(20)]
        public string MaHD { get; set; }

        public DateTime? NgayLap { get; set; }

        public decimal TongTien { get; set; }

        public decimal? GiamGia { get; set; }

        public decimal ThanhTien { get; set; }

        [StringLength(50)]
        public string PhuongThucTT { get; set; }

        [StringLength(50)]
        public string MaNV { get; set; }

        [StringLength(20)]
        public string MaTV { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; }

        public virtual NhanVien NhanVien { get; set; }

        public virtual ThanhVien ThanhVien { get; set; }
    }
}
