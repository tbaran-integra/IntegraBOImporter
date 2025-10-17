using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntegraBOImporter.Classes
{
    public class PozycjaBO
    {
        public decimal bazowaCenaZakupu { get; set; }
        public decimal cenaNetto { get; set; }
        public int idDokumentyMagazynowe { get; set; }
        public int idJednostkiMiary { get; set; }
        public int idLokalizacje { get; set; }
        public int idTowary { get; set; }
        public decimal ilosc { get; set; }
        public int MyProperty { get; set; }
        public decimal jednostkaCena { get; set; }
        public decimal jednostkaIlosc { get; set; }
        public int jednostkaMnoznik { get; set; }
        public string jednostkaNazwa { get; set; }
        public decimal jednostkaWartoscNetto { get; set; }
        public string kodDatyProdukcji { get; set; }
        public string opis { get; set; }
        public int vat { get; set; }

    }
}
