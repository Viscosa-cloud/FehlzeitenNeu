using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace FehlzeitenNeu.Klassen
{


    public class Person
    {
        public Person(string name, string vorname)
        {
            Name = name;
            Vorname = vorname;
        }

        public string Name { get; set; }
        public string Vorname { get; set; }
    }



}
