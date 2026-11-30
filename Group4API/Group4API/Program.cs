
using Group4API.DataAccessLayer;
using Group4API.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Group4API;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddDbContext<JobManagementDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

        builder.Services.AddScoped<IEmployeeRepo, EmployeeRepo>();
        builder.Services.AddScoped<IJobRepo, JobRepo>();
        builder.Services.AddScoped<IClientRepository, ClientRepository>();
        builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
        builder.Services.AddScoped<IScheduleRepository, ScheduleRepository>();
        builder.Services.AddScoped<IToolRepo, ToolRepo>();
        builder.Services.AddScoped<IMaterialRepo, MaterialRepo>();
        builder.Services.AddScoped<IVehicleRepo, VehicleRepo>();
        builder.Services.AddScoped<IFieldReportRepo, FieldReportRepo>();


        builder.Services.AddControllers();
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseAuthorization();


        app.MapControllers();

        app.Run();
    }
}
