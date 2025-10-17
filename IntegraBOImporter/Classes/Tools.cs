using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntegraBOImporter.Classes
{
    public abstract class Tools
    {
        public static DateTime ConvertToDatetime(string data)
        {
            string format = "yyMMdd";
            DateTime date = DateTime.Now;

            bool success = DateTime.TryParseExact(data, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out date);

            return date;
        }

        public static string GenerujNumerPorzadkowyBO(int idMagazyny, int miesiac, int rok, int ostatniNumer)
        {
            //0001 - id magazynu
            //mmrr
            //00010921
            //00000001 numer kolejny na 8 znakach
            string tmpNrPorzadkowy = "";
            tmpNrPorzadkowy += string.Format("{0:0000}", idMagazyny);
            tmpNrPorzadkowy += string.Format("{0:00}", miesiac);
            tmpNrPorzadkowy += string.Format("{0:00}", rok);
            tmpNrPorzadkowy += string.Format("{0:00000000}", (ostatniNumer+1));
            return tmpNrPorzadkowy;
        }

        public static string GenerujNumerBO(string Magazyn, int miesiac, int rok, int ostatniNumer, bool miesieczna)
        {
            string tmpNumer = "";
            tmpNumer += (ostatniNumer + 1).ToString();
            tmpNumer += "/BO";
            tmpNumer += string.Format("/{0}", Magazyn);
            if (miesieczna)
            { 
                tmpNumer += string.Format("/{0:00}", miesiac);
            }
            tmpNumer += string.Format("/{0:00}", rok);
            return tmpNumer;
        }

        public static string BuildIntegraConnectionString(string serwer, string baza)
        {
            string ConnectionString = "";
            SqlConnectionStringBuilder csb = new SqlConnectionStringBuilder();
            csb.DataSource = serwer;
            csb.InitialCatalog = baza;
            csb.UserID = @"sa";
            csb.Password = @"OtworSpecjalista666";

            ConnectionString = csb.ConnectionString;

            return ConnectionString;
        }
    }
}
