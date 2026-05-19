using Microsoft.EntityFrameworkCore;
using System.Diagnostics.Metrics;
using ClassLibrary1;
using Microsoft.Extensions.Configuration;

namespace CountryesContext1
{
    public class CountryesContext : DbContext
    {
            static DbContextOptions<CountryesContext> _options;

            static CountryesContext()
            {
                var builder = new ConfigurationBuilder();
                builder.SetBasePath(Directory.GetCurrentDirectory());
                builder.AddJsonFile("appsettings.json");
                var config = builder.Build();
                string? connectionString = config.GetConnectionString("DefaultConnection");

                var optionsBuilder = new DbContextOptionsBuilder<CountryesContext>();
                _options = optionsBuilder.UseSqlServer(connectionString).Options;

            }
            public CountryesContext() : base(_options)
        {
            Database.EnsureCreated();
                 if (!Continents.Any())

            {
                Continent cont1 = new Continent { Name = "Європа" };
                Continent cont2 = new Continent { Name = "Азія" };
                Continent cont3 = new Continent { Name = "Африка" };


                Continents?.Add(cont1);
                Continents?.Add(cont2);
                Continents?.Add(cont3);

                Countryes.Add(new Country { Name = "Україна", Capital = "Київ", CountPeople = 38000000, Area = 603628.0, Continents = cont1 });
                Countryes?.Add(new Country { Name = "Японія", Capital = "Токіо", CountPeople = 125000000, Area = 377975.0, Continents = cont2  });
                Countryes?.Add(new Country { Name = "Египет", Capital = "Каір", CountPeople = 110000000, Area = 1002450.0, Continents = cont3 });
                Countryes?.Add(new Country { Name = "Франція", Capital = "Париж", CountPeople = 68000000, Area = 551695.0, Continents = cont1 });
                Countryes?.Add(new Country { Name = "Индія", Capital = "Нью - Делі", CountPeople = 1428000000, Area = 3287263.0, Continents = cont2 });
                Countryes?.Add(new Country { Name = "Польща", Capital = "Варшава", CountPeople = 38000000, Area = 312696.0, Continents = cont1 });


                SaveChanges();
            }
        }

        public DbSet<Continent> Continents { get; set; }
        public DbSet<Country> Countryes { get; set; }



            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            {
                optionsBuilder.UseLazyLoadingProxies();
            }

    }
}