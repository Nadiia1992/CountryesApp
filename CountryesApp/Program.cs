using Azure;
using ClassLibrary1;
using CountryesContext1;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static System.Net.Mime.MediaTypeNames;

namespace CodeFirst.EagerLoading
{
    class MainClass
    {
        

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            try
            {

                using (var db = new CountryesContext())
                {
                    var newcoutryes = new List<Country>
                    {
                        new Country
                        {
                            Name = "Німеччина",
                            Capital = "Берлін",
                            CountPeople = 83000000,
                            Area = 357588.0,
                            Continents = db.Continents.First(c => c.Name == "Європа")
                        },

                        new Country
                        {
                            Name = "Китай",
                            Capital = "Пекін",
                            CountPeople = 1412000000,
                            Area = 9596961.0,
                            Continents = db.Continents.First(c => c.Name == "Азія")
                        },

                        new Country
                        {
                            Name = "Кенія",
                            Capital = "Найборі",
                            CountPeople = 55000000,
                            Area = 580367.0,
                            Continents = db.Continents.First(c => c.Name == "Африка")
                        },

                        new Country
                        {
                            Name = "Італія",
                            Capital = "Рим",
                            CountPeople = 59000000,
                            Area = 301240.0,
                            Continents = db.Continents.First(c => c.Name == "Європа")
                        }

                    };

                    foreach (var country in newcoutryes)
                    {
                        if (!db.Countryes.Any(c => c.Name == country.Name))
                        {
                            db.Countryes.Add(country);
                        }
                    }

                    db.SaveChanges();
                }

                static void ShowAllInfo()
                {
                    
                    Console.WriteLine("Вся інформація про країни:\n");

                    using (var db = new CountryesContext())
                    {
                        var query = (from st in db.Countryes.Include(s => s.Continents)
                                     select st).ToList();
                        int iter = 0;
                        foreach (var st in query)
                        {
                            Console.Write($"Країна #{++iter}{st.Name,15}");
                            Console.Write($"{st.Capital,15}");
                            Console.Write($"{st.CountPeople,17}");
                            Console.Write($"{st.Area,10}");
                            Console.WriteLine($"{st.Continents?.Name,10}");
                        }
                    }
                    
                }
                ShowAllInfo();


                Console.Write("\n______Назви країн: ______\n");

                using (var db = new CountryesContext())
                {
                    var quer = (from st in db.Countryes
                                 select st).ToList();
                    
                    foreach (var st in quer)
                    {
                        Console.Write($"{st.Name}\n");
                    }
                }

                Console.Write("\n______Назви столиць: ______\n");

                using (var db = new CountryesContext())
                {
                    var quer = (from st in db.Countryes
                                select st).ToList();

                    foreach (var st in quer)
                    {
                        Console.Write($"{st.Capital}\n");
                    }
                }

                Console.Write("\n______Європейські країни______\n");

                using (var db = new CountryesContext())
                {
                    var que = (from st in db.Countryes.Include(s => s.Continents).Where(s => s.Continents.Name == "Європа")
                                 select st).ToList();

                    foreach (var st in que)
                    {
                        
                        Console.Write($"{st.Name}\n");
                    }
                }

                Console.Write("\n______Країни із площею, більшою за 1002450.0.______\n");

                using (var db = new CountryesContext())
                {
                    var que = (from st in db.Countryes where(st.Area > 1002450.0)
                               select st).ToList();

                    foreach (var st in que)
                    {

                        Console.Write($"{st.Name}\n");
                    }
                }

                Console.Write("\n______Країни, у назві яких є літери «а», «е»:______\n");

                using (var db = new CountryesContext())
                {
                    var que = (from st in db.Countryes
                               where (st.Name.Contains("а") || st.Name.Contains("А") 
                               || st.Name.Contains("е") || st.Name.Contains("Е"))
                               select st).ToList();

                    foreach (var st in que)
                    {

                        Console.Write($"{st.Name}\n");
                    }
                }

                Console.Write("\n______Країни, назва яких починається з літери «а»: ______\n");

                using (var db = new CountryesContext())
                {
                    var que = (from st in db.Countryes
                               where (st.Name.StartsWith("а") || st.Name.StartsWith("А"))
                               select st).ToList();

                    foreach (var st in que)
                    {

                        Console.Write($"{st.Name}\n");
                    }
                }

                Console.Write("\n______Країни із площею, в діапазоні 312696.0 - 551695.0.______\n");

                using (var db = new CountryesContext())
                {
                    var que = (from st in db.Countryes
                               where (st.Area <= 551695.0 && st.Area >= 312696.0)
                               select st).ToList();

                    foreach (var st in que)
                    {

                        Console.Write($"{st.Name}, {st.Area}\n");
                    }
                }

                Console.Write("\n______Країни у яких кількість жителів більша за 110000000______\n");

                using (var db = new CountryesContext())
                {
                    var que = (from st in db.Countryes
                               where (st.CountPeople > 110000000)
                               select st).ToList();

                    foreach (var st in que)
                    {

                        Console.Write($"{st.Name}, {st.CountPeople}\n");
                    }
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

    }
}