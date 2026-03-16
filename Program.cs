
using KlantAPI.Data;
using KlantAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace KlantAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<AppDbContext>(options =>
            {
                options.UseInMemoryDatabase("KlantDb");
            });

            // Add services to the container.
            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                db.Klanten.AddRange
                (
                    new Klant { Naam = "Jan", Email = "jan@test.nl", Leeftijd = 30 },
                    new Klant { Naam = "Piet", Email = "piet@test.nl", Leeftijd = 41 },
                    new Klant { Naam = "Klaas", Email = "klaas@test.nl", Leeftijd = 22 }
                );
                db.Bestellingen.AddRange
                (
                    new Bestelling { Omschrijving = "Apenboter", Bedrag = 39.99, KlantId = 1 },
                    new Bestelling { Omschrijving = "Bananenpoeder", Bedrag = 19.99, KlantId = 2 },
                    new Bestelling { Omschrijving = "Caviavoer", Bedrag = 29.99, KlantId = 3 },
                    new Bestelling { Omschrijving = "Koelkast", Bedrag = 499.99, KlantId = 1 }
                );

                db.SaveChanges();
            }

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
        }
    }
}
