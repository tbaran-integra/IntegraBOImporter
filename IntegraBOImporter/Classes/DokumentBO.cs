using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntegraBOImporter.Classes
{
    internal class DokumentBO
    {
        public int idMagazyny { get; set; }
        public DateTime dataOperacji { get; set; }
        public DateTime dataWystawienia { get; set; }
        public string Numer { get; set; }
        public string NumerPorzadkowy { get; set; }

    }
}
