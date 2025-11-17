using Microsoft.EntityFrameworkCore;
using MyBooksApp;
using MyBooksData.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Har ja (faghat dar proje API) be SQLServerDbContext tu Constructor niaz dashte bashim,
//in azash obj misaze va behesh pass mide unja. (vagarna null e un!)
builder.Services.AddDbContext<SQLServerDbContext>(x =>
{
    x.UseSqlServer(CoreSettings.ConnectionStringSQLServer);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
