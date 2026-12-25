using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using be_webapi.models.db_cybersoft_marketplace;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

//using be_webapi.Models;

namespace be_webapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SQLSelectController : ControllerBase
    {
        private readonly CybersoftMarketPlaceContext _context;
        public SQLSelectController(CybersoftMarketPlaceContext context)
        {
            _context = context;
        }

        [HttpGet("GetOrderPaging")]
        public async Task<ActionResult<IEnumerable<Order>>> GetOrderPaging([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var orders = await _context.Orders
                .OrderBy(o => o.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
            return Ok(orders);
        }
        [HttpGet("GetOrderPagingRaw")]
        public async Task<ActionResult<int>> GetOrderPagingRaw([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            SqlParameter pageNumParam = new SqlParameter("@PageNumber", SqlDbType.Int){Value = pageNumber};
            SqlParameter pageSizeParam = new SqlParameter("@PageSize", SqlDbType.Int){Value = pageSize};
            string sql = @$"SELECT Id, BuyerId, TotalAmount, CreatedAt, Alias, AdditionalData, Deleted FROM Orders ORDER BY Id OFFSET (@PageNumber - 1) * @PageSize ROWS FETCH NEXT @PageSize ROWS ONLY";
            IEnumerable<OrderDTO> orders = await _context.Database.SqlQueryRaw<OrderDTO>(sql, pageNumParam, pageSizeParam).ToListAsync();

            return Ok(orders);
        }
    }
}


public class OrderDTO
{
    //  "id": 1,
    // "buyerId": "af887a87-60c7-4792-8a38-02fd95b5ba20",
    // "totalAmount": 757711,
    // "createdAt": "2026-02-12T08:59:22.353",
    // "alias": "order-BF44AD8B-B168-4078-880A-AC5724278776",
    // "additionalData": null,
    // "deleted": false,
    // "buyer": null,
    public int Id { get; set; }
    public Guid? BuyerId { get; set; }
    public decimal? TotalAmount { get; set; }
    public DateTime? CreatedAt { get; set; }
    public string? Alias { get; set; }
    public string? AdditionalData { get; set; }
    public bool? Deleted { get; set; }
   


}