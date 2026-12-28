using MSI.Domain.Entities.Personel;
using MSI.Infra.Data.SqlServer;
using MSI.Infra.IOC;
using MSI.WebAPI.BackgroundServices;
using MSI.WebAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

var csOracle = builder.Configuration.GetConnectionString("OracleDb");

var csSql = builder.Configuration.GetConnectionString("SqlServerDb");

builder.Services.AddSingleton(new SqlConnectionFactory(csSql));

builder.Services.RegisterServices();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddProblemDetails();

builder.Services.Configure<BarsaamAllPersonelSyncJobOptions>(
    builder.Configuration.GetSection("BarsaamAllPersonelSyncJob"));

builder.Services.AddHostedService<BarsaamAllPersonelBackgroundService>();
//builder.Services.AddHostedService<BarsaamImageBackgroundService>();
//builder.Services.AddHostedService<BarsaamSignatureBackgroundService>();

var app = builder.Build();

app.UseExceptionHandler();

// Configure the HTTP request pipeline.

//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();

//    app.UseSwaggerUI();
//}
app.UseSwagger();

app.UseSwaggerUI();

//app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
