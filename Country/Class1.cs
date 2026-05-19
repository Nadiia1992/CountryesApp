using System.Collections.Generic;

namespace CodeFirstManyToMany
{
    public class Country
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string Capital { get; set; }
        public int? CountPeople { get; set; }
        public double? Area { get; set; }


        public virtual Continent? Continents { get; set; }
    }
}