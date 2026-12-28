using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using be_webapi.Models;
using Microsoft.EntityFrameworkCore;
using be_webapi.Models.DTO;

namespace be_webapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SanPhamController : ControllerBase
    {
        private readonly DOTNET08_DB_DEMOContext _context;
        public SanPhamController(DOTNET08_DB_DEMOContext context)
        {
            _context = context;
        }

        [HttpGet("lay-ds-san-pham")]
        public async Task<ActionResult> getAll()
        {
            IEnumerable<SanPham> sanPhams = _context.SanPhams.ToList();
            
            return Ok(sanPhams);
        }

        [HttpGet("lay-san-pham-raw")]
        public async Task<ActionResult> getRaw()
        {
         IEnumerable<SanPham> sanPhams = _context.Database
    .SqlQueryRaw<SanPham>("SELECT ID, Ten, Gia, SoLuong, DaXoa FROM SanPhams")
    .ToList();
            return Ok(sanPhams);
        }

        [HttpPost("them-san-pham")]
        public async Task<ActionResult> create(SanPhamDTO sanPham)
        {
            SanPham sanPhamEntity = new SanPham
            {
                Ten = sanPham.Ten,
                Gia = sanPham.Gia,
                SoLuong = sanPham.SoLuong,
                DaXoa = false
            };

            _context.SanPhams.Add(sanPhamEntity);
            await _context.SaveChangesAsync();
            return Ok(_context.SanPhams.ToList());
        }

          [HttpPost("them-san-pham-raw")]
        public async Task<ActionResult> createRaw(SanPhamDTO sanPham)
        {
            await _context.Database.ExecuteSqlRawAsync(
                @$"INSERT INTO SanPhams (Ten, Gia, SoLuong, DaXoa) VALUES (N'{sanPham.Ten}', {sanPham.Gia}, {sanPham.SoLuong}, False)"
            );
            return Ok(sanPham);
        }

      
    }
}