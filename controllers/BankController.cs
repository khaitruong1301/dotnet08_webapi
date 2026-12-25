using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using be_webapi.Models.BankDB;
using Microsoft.Data.SqlClient;
using System.Data;
using Microsoft.EntityFrameworkCore;
//using be_webapi.Models;

namespace be_webapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BankController : ControllerBase
    {
        private readonly BankDBContext _context;
        public BankController(BankDBContext context)
        {
            _context = context;
        }

        [HttpPost("DemoTransaction")]
        public async Task<IActionResult> DemoTransactionLinQ([FromBody] BankTransaction transaction)
        {
            try
            {
                Account? ac1 = _context.Accounts.SingleOrDefault(a => a.AccountId == transaction.FromAccountId);
                if (ac1 == null) return NotFound($"Account with ID {transaction.FromAccountId} not found.");
                ac1.Balance -= transaction.Amount;


                Account? ac2 = _context.Accounts.SingleOrDefault(a => a.AccountId == transaction.ToAccountId);
                if (ac2 == null) return NotFound($"Account with ID {transaction.ToAccountId} not found.");
                ac2.Balance += transaction.Amount;
                await _context.SaveChangesAsync();
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpPost("DemoTransactionSQLRaw")]
        public async Task<IActionResult> DemoTransactionSQLRaw([FromBody] BankTransaction transaction)
        {
            try
            {
                await _context.Database.BeginTransactionAsync();
                //Tạo biến sql (đối tượng param sql)
                SqlParameter sqlAccountID = new SqlParameter("@AccountID", SqlDbType.Int) { Value = transaction.FromAccountId };
                SqlParameter sqlAmount = new SqlParameter("@Amount", SqlDbType.Decimal) { Value = transaction.Amount };

                //Khối lệnh xử lý
                string SQLUpdate = @$"
                    UPDATE Accounts SET Balance = Balance - @Amount WHERE account_id = @AccountID;
                ";
                int rowsAffectedFrom = await _context.Database.ExecuteSqlRawAsync(
                   SQLUpdate,
                   sqlAmount,
                   sqlAccountID
               );
                SqlParameter sqlAccountTo = new SqlParameter("@AccountIDTo", SqlDbType.Int) { Value = transaction.ToAccountId };
                string SQLUpdateTo = @$"
                    UPDATE Accounts SET Balance = Balance + @Amount WHERE account_id = @AccountIDTo;
                ";
                int rowsAffectedTo = await _context.Database.ExecuteSqlRawAsync(
                    SQLUpdateTo,
                    sqlAmount,
                    sqlAccountTo
                );
                if(rowsAffectedFrom == 0 || rowsAffectedTo == 0)
                {
                    await _context.Database.RollbackTransactionAsync();
                    return NotFound("One or both accounts not found or update failed.");
                }
                //commit 
                await _context.Database.CommitTransactionAsync();

                return Ok();
            }
            catch (Exception ex)
            {
                await _context.Database.RollbackTransactionAsync();
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}

public class BankTransaction
{
    public int FromAccountId { get; set; }
    public int ToAccountId { get; set; }
    public decimal Amount { get; set; }
}