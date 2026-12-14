
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
public class NhanVien
{
    [Key]
    public int ID { get; set; }
    [StringLength(50)]
    public string Ho { get; set; }
    [StringLength(50)]
    public string Ten { get; set; }
    public DateTime NgaySinh { get; set; }
    [StringLength(200)]
    public string DiaChi { get; set; }
    [StringLength(100)]
    public string Email { get; set; }
    [StringLength(20)]
    public string SoDienThoai { get; set; }
    public bool DaXoa { get; set; }
}