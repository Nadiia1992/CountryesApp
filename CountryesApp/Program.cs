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
                            Continents = db.Continents.FirstOrDefault(c => c.Name == "Європа")
                        },

                        new Country
                        {
                            Name = "Китай",
                            Capital = "Пекін",
                            CountPeople = 1412000000,
                            Area = 9596961.0,
                            Continents = db.Continents.FirstOrDefault(c => c.Name == "Азія")
                        },

                        new Country
                        {
                            Name = "Кенія",
                            Capital = "Найробі",
                            CountPeople = 55000000,
                            Area = 580367.0,
                            Continents = db.Continents.FirstOrDefault(c => c.Name == "Африка")
                        },

                        new Country
                        {
                            Name = "Італія",
                            Capital = "Рим",
                            CountPeople = 59000000,
                            Area = 301240.0,
                            Continents = db.Continents.FirstOrDefault(c => c.Name == "Європа")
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


                while (true)
                {
                    Console.Clear();
                    Console.WriteLine("1. Показати всі континенти");
                    Console.WriteLine("2. Додати континент");
                    Console.WriteLine("3. Редагувати континент");
                    Console.WriteLine("4. Видалити континент");
                    Console.WriteLine("5. Показати всі країни");
                    Console.WriteLine("6. Показати країни конкретного континенту");
                    Console.WriteLine("7. Додати країну");
                    Console.WriteLine("8. Редагувати країну");
                    Console.WriteLine("9. Видалити країну");
                    Console.WriteLine("0. Вихід");
                    int result = int.Parse(Console.ReadLine()!);
                    switch (result)
                    {
                        case 1:
                            ShowAllContinents();
                            break;
                        case 2:
                            AddNewContinent();
                            break;
                        case 3:
                            EditContinent();
                            break;
                        case 4:
                            RemoveContinent();
                            break;
                        case 5:
                            ShowAllCountries();
                            break;
                        case 6:
                            ShowCountryesByContinent();
                            break;
                        case 7:
                            AddNewCountry();
                            break;
                        case 8:
                            EditCountry();
                            break;
                        case 9:
                            RemoveCountry();
                            break;
                        case 0:
                            return;
                    }
                    ;
                    
                    Console.WriteLine("Вся інформація про країни:\n");

                    static void ShowAllContinents()
                    {
                        Console.Clear();
                    using (var db = new CountryesContext())
                    {
                            var query = from co in db.Continents
                                        select co;
                        int iter = 0;
                            foreach (var i in query)
                                Console.WriteLine($"Континент #{++iter} {i.Name}");
                        }
                        Console.ReadKey();
                    }
                    
                }
                ShowAllInfo();

                    static void AddNewContinent()
                    {
                        Console.Clear();
                        string continentname;
                        do
                        {
                            Console.WriteLine("Введіть назву нового континенту: ");
                            continentname = Console.ReadLine()!;
                        }
                        while (continentname.Trim().IsNullOrEmpty());
                using (var db = new CountryesContext())
                {
                            var continent = new Continent { Name = continentname };
                            db.Continents.Add(continent);
                            db.SaveChanges();
                            Console.WriteLine("Континент успішно додано!");
                    
                    foreach (var st in quer)
                    {
                        Console.Write($"{st.Name}\n");
                    }
                        Console.ReadKey();
                }

                Console.Write("\n______Назви столиць: ______\n");

                    static void EditContinent()
                    {
                        Console.Clear();
                using (var db = new CountryesContext())
                {
                            Console.WriteLine("Введіть порядковий номер континенту: ");
                            int number = int.Parse(Console.ReadLine()!);
                            var query = (from gr in db.Continents
                                         select gr).ToList()[number - 1];
                            string continentname;
                            do
                    {
                                Console.WriteLine("Введіть нову назву континенту: ");
                                continentname = Console.ReadLine()!;
                    }
                            while (continentname.Trim().IsNullOrEmpty());
                            query.Name = continentname;
                            db.SaveChanges();
                            Console.WriteLine("Континент успішно змінено!");
                }
                        Console.ReadKey();
                    }

                Console.Write("\n______Європейські країни______\n");

                    static void RemoveContinent()
                    {
                        Console.Clear();
                using (var db = new CountryesContext())
                {
                            Console.WriteLine("Введіть порядковий номер континенту: ");
                            int number = int.Parse(Console.ReadLine()!);
                            var query = (from gr in db.Continents
                                         select gr).ToList()[number - 1];
                            db.Continents.RemoveRange(query);
                            db.SaveChanges();
                            Console.WriteLine("Континент успішно видалено!");
                    }
                        Console.ReadKey();
                }

                    static void ShowAllCountries()
                    {
                        Console.Clear();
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

                        Console.Write($"{st.Name}\n");
                    }
                        Console.ReadKey();
                }

                    static void ShowCountryesByContinent()

                    {
                        Console.Clear();
                using (var db = new CountryesContext())
                {
                            Console.WriteLine("Введіть порядковий номер континенту: ");
                            int number = int.Parse(Console.ReadLine()!);
                            var query = (from gr in db.Continents
                                         select gr).ToList()[number - 1];
                            int iter = 0;
                            foreach (var st in query.Countryes!)
                    {
                                Console.Write($"Країна #{++iter}{st.Name,15}");
                                Console.Write($"{st.Capital,15}");
                                Console.Write($"{st.CountPeople,17}");
                                Console.Write($"{st.Area,10}");
                                Console.WriteLine($"{st.Continents?.Name,10}");
                            }
                    }
                        Console.ReadKey();
                }


                    static void AddNewCountry()
                    {
                        Console.Clear();
                        string name, capital;

                using (var db = new CountryesContext())
                {
                            do
                            {
                                Console.WriteLine("Введіть ім'я країни: ");
                                name = Console.ReadLine()!;
                            }
                            while (Name.Trim().IsNullOrEmpty());
                            do
                    {
                                Console.WriteLine("Введіть ім'я столиці: ");
                                capital = Console.ReadLine()!;
                            }
                            while (capital.Trim().IsNullOrEmpty());
                            Console.WriteLine("Введіть кількість жильців: ");
                            int countPeople = int.Parse(Console.ReadLine()!);
                            Console.WriteLine("Введіть площу країни: ");
                            double area = double.Parse(Console.ReadLine()!);
                            Console.WriteLine("Введіть порядковий номер континенту: ");
                            int number = int.Parse(Console.ReadLine()!);
                            var query = (from gr in db.Continents
                                         select gr).ToList()[number - 1];
                            var st = new Country { Name = name, Capital = capital, CountPeople = countPeople, Area = area, Continents = query };
                            db.Countryes?.Add(st);
                            db.SaveChanges();
                            Console.WriteLine("Країну успішно додано!");

                        Console.Write($"{st.Name}\n");
                    }
                        Console.ReadKey();
                }

                    static void EditCountry()
                    {
                        Console.Clear();
                        string name, capital;

                using (var db = new CountryesContext())
                {
                            Console.WriteLine("Введіть порядковий номер країни: ");
                            int number = int.Parse(Console.ReadLine()!);
                            var country = (from st in db.Countryes
                                           select st).ToList()[number - 1];
                            do
                            {
                                Console.WriteLine("Введіть назву країни: ");
                                name = Console.ReadLine()!;
                            }
                            while (name.Trim().IsNullOrEmpty());
                            do
                            {
                                Console.WriteLine("Введіть ім'я столиці: ");

                                capital = Console.ReadLine()!;
                            }
                            while (capital.Trim().IsNullOrEmpty());
                            Console.WriteLine("Введіть кількість жильців: ");
                            int countPeople = int.Parse(Console.ReadLine()!);
                            Console.WriteLine("Введіть площу країни: ");
                            double area = double.Parse(Console.ReadLine()!);
                            Console.WriteLine("Введіть порядковий номер континенту: ");
                            int num = int.Parse(Console.ReadLine()!);
                            var continent = (from gr in db.Continents
                                             select gr).ToList()[num - 1];
                            country.Name = name;
                            country.Capital = capital;
                            country.CountPeople = countPeople;
                            country.Area = area;
                            country.Continents = continent;
                            db.SaveChanges();
                            Console.WriteLine("Дані країни успішно змінено!");

                        Console.Write($"{st.Name}, {st.Area}\n");
                    }
                        Console.ReadKey();
                }

                    static void RemoveCountry()
                    {
                        Console.Clear();
                using (var db = new CountryesContext())
                {
                            Console.WriteLine("Введіть порядковий номер країни: ");
                            int numbe = int.Parse(Console.ReadLine()!);
                            var countr = (from st in db.Countryes
                                          select st).ToList()[numbe - 1];
                            db.Countryes.RemoveRange(countr);
                            db.SaveChanges();
                            Console.WriteLine("Країну успішно видалено!");

                        }
                        Console.ReadKey();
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