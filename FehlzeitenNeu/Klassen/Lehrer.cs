using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FehlzeitenNeu.Klassen
{
    public class Lehrer : Person
    {
        public bool IstBereichsleiter { get; set; }

        public Lehrer(string vorname, string name, bool bereichsleiter)
            : base(name, vorname)
        {
            IstBereichsleiter = bereichsleiter;
        }

        public override string ToString()
        {
            return $"{Vorname} {Name}";
        }
    }
}
