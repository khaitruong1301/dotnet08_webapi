using be_webapi.Models;
using be_webapi.models.db_cybersoft_marketplace;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Proxies;
using Microsoft.Extensions.Options;
using be_webapi.Models.BankDB;
var builder = WebApplication.CreateBuilder(args);

//DI service controller
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
builder.Services.AddEndpointsApiExplorer();

string connectionString = builder.Configuration.GetConnectionString("db_net08_demo");
//sử dụng ef framework
builder.Services.AddDbContext<DOTNET08_DB_DEMOContext>((options =>
    options.UseSqlServer(connectionString)
));



string connectionCybersoftMarketPlace = builder.Configuration.GetConnectionString("db_cybersoft_marketplace");
builder.Services.AddDbContext<CybersoftMarketPlaceContext>((options =>
    options.UseSqlServer(connectionCybersoftMarketPlace).UseLazyLoadingProxies(false)
));

string connectionBankDb = builder.Configuration.GetConnectionString("db_bankdb");
builder.Services.AddDbContext<BankDBContext>((options =>
    options.UseSqlServer(connectionBankDb).UseLazyLoadingProxies(false)
));



/*addscope: dbcontext -> 1 request lifetime,
 addtransient: -> 1 instance per usage,
 addsingleton -> 1 instance for the entire application */

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


//Sử dụng các controller đã đăng ký
app.MapControllers();



app.UseHttpsRedirection();


app.Run();


