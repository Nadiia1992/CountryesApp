using System.Collections.Generic;

namespace ClassLibrary1
{
    public class Continent
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public virtual ICollection<Country>? Countryes { get; set; }
    }
}