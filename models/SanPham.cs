
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;public class SanPham
{
    [Key]
    public int ID { get; set; }
    [StringLength(100)]
    public string Ten { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal Gia { get; set; }
    public double SoLuong { get; set; }
    public bool DaXoa { get; set; }
    [StringLength(50)]
    public string MoTa { get; set; }
}


