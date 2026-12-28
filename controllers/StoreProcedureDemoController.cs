using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using System.Collections;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using System.Data;
using Castle.Core.Internal;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Reflection;
using be_webapi.models.db_cybersoft_marketplace;
//using be_webapi.Models;

namespace be_webapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StoreProcedureDemoController : ControllerBase
    {
        private readonly CybersoftMarketPlaceContext _context;
        public StoreProcedureDemoController(CybersoftMarketPlaceContext context)
        {
            _context = context;
        }

        [HttpGet("GetStoreDynamic")]
        public async Task<ActionResult> GetStoreDynamic()
        {
            // SqlParameter @TableName = new SqlParameter("@TableName", SqlDbType.NVarChar, 50) { Value = "Products" };
            // SqlParameter @Columns = new SqlParameter("@Columns", SqlDbType.NVarChar, 255) { Value = "ID, ShopId, CategoryId, Name" };
            // SqlParameter @OrderBy = new SqlParameter("@OrderBy", SqlDbType.NVarChar, 50) { Value = "ID" };
            // SqlParameter @PageNumber = new SqlParameter("@PageNumber", SqlDbType.Int) { Value = 1 };
            // SqlParameter @PageSize = new SqlParameter("@PageSize", SqlDbType.Int) { Value = 10 };

            // IEnumerable<ProductFromStoreProcedureDTO> res = _context.Database.
            // SqlQueryRaw<ProductFromStoreProcedureDTO>("EXEC dbo.SelectDynamicDataPaging_JSON @TableName = @TableName, @Columns = @Columns, @OrderBy = @OrderBy, @PageNumber = @PageNumber, @PageSize = @PageSize",
            // @TableName, @Columns, @OrderBy, @PageNumber, @PageSize);

            IEnumerable<ProductFromStoreProcedureDTO> res = await SelectDynamicStorePaging<ProductFromStoreProcedureDTO>(3,20);
            return Ok(res);
        }

        public async Task<IEnumerable<T>> SelectDynamicStorePaging<T>(int pageNumber=1, int pageSize=10)
        {
            //Lấy ra tên [Table(tableName)] trên class T hoặc lấy tên class 
            string tableName = typeof(T).GetAttribute<TableAttribute>()?.Name ?? typeof(T).Name;
            PropertyInfo[] properties = typeof(T).GetProperties();// List<string> [id,name]
            string strColumns = $@"{string.Join(", ", properties.Select(p => p.Name))}"; //"id,name"


            SqlParameter @TableName = new SqlParameter("@TableName", SqlDbType.NVarChar, 50) { Value = tableName };
            SqlParameter @Columns = new SqlParameter("@Columns", SqlDbType.NVarChar, 255) { Value = strColumns };
            SqlParameter @OrderBy = new SqlParameter("@OrderBy", SqlDbType.NVarChar, 50) { Value = "id" };
            SqlParameter @PageNumber = new SqlParameter("@PageNumber", SqlDbType.Int) { Value = pageNumber };
            SqlParameter @PageSize = new SqlParameter("@PageSize", SqlDbType.Int) { Value = pageSize };

            IEnumerable<T> res = _context.Database.
            SqlQueryRaw<T>("EXEC dbo.SelectDynamicDataPaging_JSON @TableName = @TableName, @Columns = @Columns, @OrderBy = @OrderBy, @PageNumber = @PageNumber, @PageSize = @PageSize",
            @TableName, @Columns, @OrderBy, @PageNumber, @PageSize);
            return res;
        }
        [HttpPost]
        [Route("InsertDynamicData")]
        public async Task<ActionResult> InsertProduct([FromBody] ProductInsertDTO model)
        {
             await InsertDynamicData(model);
            return Ok();
        }


        public async Task InsertDynamicData<T>(T modelDTO)
        {
            try{
            string tableName = typeof(T).GetAttribute<TableAttribute>()?.Name ?? typeof(T).Name;
            PropertyInfo[] properties = typeof(T).GetProperties();
            string strColumns = $@"{string.Join(", ", properties.Select(p => p.Name))}";
            List<string> lstCol = properties.Select(p => p.Name).ToList();

            string strValues = $"[{string.Join(", ", lstCol.Select(c => $"\"{properties.First(p => p.Name == c).GetValue(modelDTO)}\""))}]";

            SqlParameter @TableName = new SqlParameter("@TableName", SqlDbType.NVarChar, 50) { Value = tableName };
            SqlParameter @Columns = new SqlParameter("@Columns", SqlDbType.NVarChar, 255) { Value = strColumns };
            SqlParameter @ValuesJSON = new SqlParameter("@ValuesJSON", SqlDbType.NVarChar) { Value = strValues };

            var rowsAffected = await _context.Database.SqlQueryRaw<int>("EXEC dbo.insertDynamicData_Json @TableName = @TableName, @Columns = @Columns, @ValuesJSON = @ValuesJSON",
                @TableName, @Columns, @ValuesJSON).ToListAsync();
        }
            catch(Exception ex){
                // Handle exception or log it
                Console.WriteLine(ex.Message);
            }



    }



}

[Table("Products")]
public class ProductFromStoreProcedureDTO {
    public int Id { get; set; }
    public int ShopId { get; set; }
    public int CategoryId { get; set; }
    public string Name { get; set; }
}

// 'ShopId,CategoryId,Name,Description,Alias,AdditionalData,Deleted,Image,DisplayPrice',
[Table("Products")]
public class ProductInsertDTO {
    public int ShopId { get; set; }
    public int CategoryId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Alias { get; set; }

    public decimal DisplayPrice { get; set; }
}


[Table("Products")]
public class ProductDTO2 {
    public int Id { get; set; }
    public int ShopId { get; set; }
    public int CategoryId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Image{get;set;}
}
}