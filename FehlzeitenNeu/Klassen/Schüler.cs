using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace FehlzeitenNeu.Klassen
{
    using System;
    using System.Collections.Generic;

    public class Schüler : Person
    {
        public DateTime Geburtsdatum { get; set; }
        public int AnfahrtKM { get; set; }
        public bool Buskarte { get; set; }

        public List<Fehlzeit> Fehlzeiten { get; set; }

        public Schüler(string name, string vorname, DateTime geburt, int anfahrt)
            : base(name, vorname)
        {
            Geburtsdatum = geburt;
            AnfahrtKM = anfahrt;
            Buskarte = anfahrt >= 5;
            Fehlzeiten = new List<Fehlzeit>();
        }

        public override string ToString()
        {
            return $"{Vorname[0]}.{Name}";
        }
    }

}
