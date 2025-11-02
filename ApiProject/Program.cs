using Microsoft.EntityFrameworkCore;

namespace ApiProject
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers();

            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddDbContext<Models.ITI_newContext>(
                op => op.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
            );
            //builder.Services.AddScoped<Repository.CourseRepo>();
            builder.Services.AddScoped(typeof(Repository.GenericRepository<>));
            builder.Services.AddScoped<UnitWork.UnitOfWork>();
            builder.Services.AddSwaggerGen();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowLocalhost",
                    policy =>
                    {
                        policy
                            .WithOrigins("http://localhost:5500", "http://127.0.0.1:5500","http://localhost:3000","null")
                            .AllowAnyHeader()
                            .AllowAnyMethod();
                    });
            });

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseCors("AllowLocalhost");

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
