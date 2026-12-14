using be_webapi.Models;
using Microsoft.EntityFrameworkCore;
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


