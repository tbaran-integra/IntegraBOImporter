using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntegraBOImporter.Classes
{
    public class PozycjaImport
    {
        public string SymbolMagazynu { get; set; }
        public string NumerKatalogowyTowaru { get; set; }
        public string NazwaTowaru { get; set; }
        public string Ilosc { get; set; }
        public string Jm { get; set; }
        public string CenaZakupuNetto { get; set; }
        public string CenaSprzedazyNetto { get; set; }
        public string StawkaVat { get; set; }
        public string PKWiU { get; set; }
        public string Indeks { get; set; }
        public string GrupaGlownaTowaru { get; set; }
        public string Podgrupa1Towaru { get; set; }
        public string Podgrupa2Towaru { get; set; }
        public string OpisTowaruPodstawowy { get; set; }
        public string Uwagi { get; set; }
        public string Dostawca { get; set; }
        public string Producent { get; set; }
        public string DataDostawy { get; set; }
    }

}
