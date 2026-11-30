using Group4MVC.Services;

namespace Group4MVC
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            // Used ai for controller config, when I added a reference to the api the dependency injection broke, this fixes it
            builder.Services.AddControllersWithViews()
                .ConfigureApplicationPartManager(manager =>
                {
                    var apiPart = manager.ApplicationParts
                        .FirstOrDefault(part => part.Name == "Group4API");

                    if (apiPart != null)
                    {
                        manager.ApplicationParts.Remove(apiPart);
                    }
                });

            builder.Services.AddHttpClient<IApiService, ApiService>(
                    client => { client.BaseAddress = new Uri("http://localhost:5280/"); }
                );

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
