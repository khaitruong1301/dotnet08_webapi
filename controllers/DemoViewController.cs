using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using System.Collections;
using be_webapi.models.db_cybersoft_marketplace;
//using be_webapi.Models;

namespace be_webapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DemoViewController : ControllerBase
    {   
        private readonly CybersoftMarketPlaceContext _context;
        public DemoViewController(CybersoftMarketPlaceContext context)
        {
            _context = context;
        }

        [HttpGet("GetViewDetail")]
        public async Task<ActionResult> GetViewDetail()
        {
            IEnumerable<GetProductDetailCategory> result = await _context.GetProductDetailCategories.Skip(0).Take(10).ToListAsync();
    

            return Ok(result);
        }

       
    }
}