using GymManagementSystemG02.Contexts;
using GymManagementSystemG02.Repositories;
using GymManagementSystemG02.Services.Classes;
using GymManagementSystemG02.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystemG02
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews(options =>
            {
                // Friendly message when a dropdown value (like the "Choose a specialty" option) can't be bound
                options.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor((value, field) => $"Please choose a valid {field}");
            });

            builder.Services.AddDbContext<GymDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            // AutoMapper: the overload that takes a configuration action plus the assembly to scan for Profiles
            builder.Services.AddAutoMapper(cfg => { }, typeof(Program).Assembly);

            // Repositories
            builder.Services.AddScoped<IPlanRepository, PlanRepository>();
            builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();
            builder.Services.AddScoped<IMemberRepository, MemberRepository>();
            builder.Services.AddScoped<ITrainerRepository, TrainerRepository>();
            builder.Services.AddScoped<ISessionRepository, SessionRepository>();

            // Services
            builder.Services.AddScoped<IPlanService, PlanService>();
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddScoped<ITrainerService, TrainerService>();
            builder.Services.AddScoped<IMembershipService, MembershipService>();
            builder.Services.AddScoped<ISessionService, SessionService>();

            // Files: uploads, reads and deletes for every module that needs them
            builder.Services.AddScoped<IAttachmentService, AttachmentService>();

            var app = builder.Build();

            // Create the database and apply the EF Core migrations at startup, so a fresh
            // clone only needs a valid connection string (see README.md).
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<GymDbContext>();
                var startupLogger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
                try
                {
                    db.Database.Migrate();
                }
                catch (Exception ex)
                {
                    startupLogger.LogError(ex, "Could not create or update the database. Check ConnectionStrings:DefaultConnection in appsettings.json (see README.md).");
                }
            }

            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Plan}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
