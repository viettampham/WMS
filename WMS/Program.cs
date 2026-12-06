
using Microsoft.EntityFrameworkCore;
using WMS.Mappings;
using WMS.Models;
using WMS.Models.Request;
using WMS.Services.impl;
using WMS.Services.Service;
using Hangfire;
using Hangfire.SqlServer;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<LienVietStorageContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.Configure<EmailSetting>(
    builder.Configuration.GetSection("EmailSettings"));

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//add hangfire
builder.Services.AddHangfire(configuration =>
    configuration
        .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
        .UseSimpleAssemblyNameTypeSerializer()
        .UseRecommendedSerializerSettings()
        .UseSqlServerStorage(
            builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddHangfireServer();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<IDeclareContService, DeclareContService>();
builder.Services.AddScoped<IAuditService, AuditService>();
builder.Services.AddScoped<ILeaveRequest, LeaveRequestService>();
builder.Services.AddAutoMapper(typeof(MappingProfile));
builder.Services.AddHttpContextAccessor();

builder.Services.AddCors(options =>
{
    options.AddPolicy("MyPolicy",
    policy =>
    {
        policy
    .AllowAnyOrigin()
    .AllowAnyHeader()
    .AllowAnyMethod();
    });
});


var app = builder.Build();
app.UseHangfireDashboard("/hangfire");


RecurringJob.AddOrUpdate<IUserService>(
    "get-data-check-in-out",
    service => service.GetDataChamCong(),
    "*/50 * * * *",
    TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time")
);

RecurringJob.AddOrUpdate<IUserService>(
    "auto-regis-lunch",
    service => service.AutoRegisLunch(),
    "0 20 * * *",
    TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time")
);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors("MyPolicy");
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
