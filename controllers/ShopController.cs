using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using be_webapi.models.db_cybersoft_marketplace;

namespace be_webapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShopController : ControllerBase
    {
        private readonly CybersoftMarketPlaceContext _context;
        public ShopController(CybersoftMarketPlaceContext context)
        {
            _context = context;
        }

        [HttpGet("getCategoryFromShop")]
        public async Task<ActionResult> GetCategoryFromShop()
        {

            // List<CategoryFromShopDTO> result = await _context.Categories.Select(row => new CategoryFromShopDTO()
            // {
            //     CategoryId = row.Id,
            //     CategoryName = row.Name,
            //     ShopId = row.Shop.Id,
            //     ShopName = row.Shop.ShopName

            // }).ToListAsync();
            //Lỗi
            var result = await _context.Categories.Include(item => item.Shop).Select(row => new CategoryFromShopDTO()
            {
                CategoryId = row.Id,
                CategoryName = row.Name,
                ShopId = row.Shop.Id,
                ShopName = row.Shop.ShopName
            }).ToListAsync();

            // var result = await _context.Categories.Join(
            //     _context.Shops,
            //     category => category.ShopId,
            //     shop => shop.Id,
            //     (category, shop) => new CategoryFromShopDTO()
            //     {
            //         CategoryId = category.Id,
            //         CategoryName = category.Name,
            //         ShopId = shop.Id,
            //         ShopName = shop.ShopName
            //     }
            // ).ToListAsync();

            //Dùng dynamic 
            // List<dynamic> lstResult = new List<dynamic>();
            // foreach (var itemGroup in result.GroupBy(i => new { ShopId = i.ShopId, Name = i.ShopName }))
            // {
            //     //Xử lý thuộc tính group
            //     dynamic newItem = new
            //     {
            //         ShopId = itemGroup.Key.ShopId,
            //         ShopName = itemGroup.Key.Name,
            //         //Xử lý thuộc tính array category
            //         Categories = result.Where(item => item.ShopId == itemGroup.Key.ShopId)
            //                                    .Select(item => new
            //                                    {
            //                                        CategoryId = item.CategoryId,
            //                                        CategoryName = item.CategoryName
            //                                    }).ToList()
            //     };
            //     lstResult.Add(newItem);
            // }
            List<ResultDTOCategoryByShopDTO> lstResult = new List<ResultDTOCategoryByShopDTO>();
            foreach (var itemGroup in result.GroupBy(i => new { ShopId = i.ShopId, ShopName = i.ShopName }))
            {
                //xử lý gôm nhóm shopid
                ResultDTOCategoryByShopDTO newItem = new ResultDTOCategoryByShopDTO();
                newItem.ShopId = itemGroup.Key.ShopId;
                newItem.ShopName = itemGroup.Key.ShopName;
                //Xử lý list Category cho shop hiện tại
                newItem.Categories = result.Where(item => item.ShopId == newItem.ShopId).Select(item => new CategoryDTO()
                {
                    CategoryId = item.CategoryId,
                    CategoryName = item.CategoryName
                }).ToList();
                lstResult.Add(newItem);
            }
            return Ok(lstResult);
        }
    }
}
