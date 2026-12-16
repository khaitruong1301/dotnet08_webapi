using System;
using System.Collections.Generic;

namespace be_webapi.models.db_dotnet_demo_db_first;

public partial class NhanVien
{
    public int Id { get; set; }

    public string? Ho { get; set; }

    public string? Ten { get; set; }

    public DateOnly? NgaySinh { get; set; }

    public string? DiaChi { get; set; }

    public string? Email { get; set; }

    public string? SoDienThoai { get; set; }

    public bool? DaXoa { get; set; }

    public string? MoTa { get; set; }
}
