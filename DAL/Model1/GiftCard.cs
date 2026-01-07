namespace DAL.Model1
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("GiftCard")]
    public partial class GiftCard
    {
        [Key]
        [StringLength(50)]
        public string Serial { get; set; }

        public decimal SoDu { get; set; }

        [Column(TypeName = "date")]
        public DateTime NgayHetHan { get; set; }
    }
}
