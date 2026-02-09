using FehlzeitenNeu.Klassen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FehlzeitenNeu.Klassen
{
    public class Fehlzeit
    {
        public DateTime Datum { get; set; }
        public int Anzahl { get; set; }
        public bool Entschuldigt { get; set; }

        public Fehlzeit(DateTime datum, int anzahl, bool entschuldigt)
        {
            Datum = datum;
            Anzahl = anzahl;
            Entschuldigt = entschuldigt;
        }
    }

}
