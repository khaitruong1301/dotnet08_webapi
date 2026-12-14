use DOTNET08_DB_DEMO_CODE_FIRST;


insert INTO SanPhams (Ten, Gia,SoLuong, DaXoa)
VALUES
(N'San Pham 1', 100000, 10, 0),
(N'San Pham 2', 200000, 20, 0),
(N'San Pham 3', 300000, 30, False);


select tblSP.ID, tblSP.Ten, tblSP.Gia, tblSP.SoLuong, tblSP.DaXoa
from SanPhams as tblSP;



