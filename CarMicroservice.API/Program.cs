using CarMicroservice.API.src.Data;
using CarMicroservice.API.src.Kafka;
using CarMicroservice.API.src.Repositories;
using CarMicroservice.API.src.Repositories.Interface;
using CarMicroservice.API.src.Services;
using CarMicroservice.API.src.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CarMicroService.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("CarMSCors", policy =>
                {
                    policy.AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader();
                });
            });


            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<DatabaseContext>((options)=>options.UseNpgsql(builder.Configuration["ConnectionStrings:Default"]));

            builder.Services.AddControllers().AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
            });

          //  builder.Services.AddHostedService<KafkaConsumerService>();

            builder.Services.AddSingleton<KafkaActions>();

            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<ICarRepository, CarRepository>();
            builder.Services.AddScoped<IFeatureCatgeoryRepository, FeatureCategoryRepository>();
            builder.Services.AddScoped<ICarFeatureRepository, CarFeatureRepository>();
            builder.Services.AddScoped<IAddressRepsoitory, AddressRepository>();


            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IFeatureCategoryService, FeatureCategoryService>();
            builder.Services.AddScoped<ICarService, CarService>();

            var app = builder.Build();

            app.UseCors("CarMSCors");

            app.MapControllers();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(options => {
                    options.SwaggerEndpoint("/swagger/v1/swagger.json", "API V1");
                    options.RoutePrefix = string.Empty;
                });
            }

            app.Run();
        }
    }
}



