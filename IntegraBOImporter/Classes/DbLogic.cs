using IntegraBOImporter.Data;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace IntegraBOImporter.Classes
{
    public abstract class DbLogic
    {
        public static int GetIdMagazyny(Database db, string magazyn)
        {
            int id = 0;
            string sqlCommand = @"select top 1 id "
                    + @"from magazyny "
                    + @"where symbol = @magazyn ";

            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter(@"@magazyn", magazyn));

            try
            {
                id = (int)db.ExecuteScalar(sqlCommand, sqlParameters);
                //db.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                //db.Dispose();
            }

            return id;
        }
        public static int GetLastBONumber(Database db, int idMagazyny, int year)
        {
            //select max(cast(right(numerporzadkowy,7) as int)) as numer from dokumentymagazynowe where typ = 'BO' and idMagazyny = 1
            int numer = 0;
            string sqlCommand = @"select isnull(max(cast(right(numerporzadkowy,7) as int)),0) as numer "
                    + @"from dokumentymagazynowe "
                    + @"where typ = 'BO' "
                    + @"and substring(numerPorzadkowy, 7,2) = @year "
                    + @"and idMagazyny = @idMagazyny ";
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter(@"@idMagazyny", idMagazyny));
            sqlParameters.Add(new SqlParameter(@"@year", year));

            try
            {
                numer = (int)db.ExecuteScalar(sqlCommand, sqlParameters);
                //db.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                //db.Dispose();
            }

            return numer;
        }

        public static int GetLastBONumberMonth(Database db, int idMagazyny)
        {
            //select max(cast(right(numerporzadkowy,7) as int)) as numer from dokumentymagazynowe where typ = 'BO' and idMagazyny = 1
            int numer = 0;
            string sqlCommand = @"select isnull(max(cast(right(numerporzadkowy,7) as int)),0) as numer "
                    + @"from dokumentymagazynowe "
                    + @"where typ = 'BO' "
                    + @"and idMagazyny = @idMagazyny ";
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter(@"@idMagazyny", idMagazyny));

            try
            {
                numer = (int)db.ExecuteScalar(sqlCommand, sqlParameters);
                //db.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                //db.Dispose();
            }

            return numer;
        }

        public static int GetIdJednoskaMiary(Database db, string numerKatalogowy)
        {
            //select max(cast(right(numerporzadkowy,7) as int)) as numer from dokumentymagazynowe where typ = 'BO' and idMagazyny = 1
            int id = 0;
            string sqlCommand = @"select top 1 idjednostkimiary "
                    + @"from Towary "
                    + @"where nrkatalogowy = @numerKatalogowy ";
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter(@"@numerKatalogowy", numerKatalogowy));

            try
            {
                id = (int)db.ExecuteScalar(sqlCommand, sqlParameters);
                //db.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                //db.Dispose();
            }

            return id;
        }

        public static int GetIdJednoskaMiaryByIdTowary(Database db, int idTowary)
        {
            //select max(cast(right(numerporzadkowy,7) as int)) as numer from dokumentymagazynowe where typ = 'BO' and idMagazyny = 1
            int id = 0;
            string sqlCommand = @"select top 1 idjednostkimiary "
                    + @"from Towary "
                    + @"where id = @idTowary ";
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter(@"@idTowary", idTowary));

            try
            {
                id = (int)db.ExecuteScalar(sqlCommand, sqlParameters);
                //db.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                //db.Dispose();
            }

            return id;
        }

        public static int GetIdTowary(Database db, string numerKatalogowy)
        {
            //select max(cast(right(numerporzadkowy,7) as int)) as numer from dokumentymagazynowe where typ = 'BO' and idMagazyny = 1
            int id = 0;
            string sqlCommand = @"select top 1 id "
                    + @"from Towary "
                    + @"where nrkatalogowy = @numerKatalogowy ";
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter(@"@numerKatalogowy", numerKatalogowy));

            try
            {
                id = (int)db.ExecuteScalar(sqlCommand, sqlParameters);
                //db.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                //db.Dispose();
            }

            return id;
        }

        public static int GetIdLokalizacje(Database db, int idTowary, int idMagazyny)
        {
            //select max(cast(right(numerporzadkowy,7) as int)) as numer from dokumentymagazynowe where typ = 'BO' and idMagazyny = 1
            int id = 0;
            string sqlCommand = @"select top 1 idLokalizacje "
                    + @"from LokalizacjeTowarow "
                    + @"where idMagazyny = @idMagazyny and idTowary = @idTowary order by id desc ";
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter(@"@idTowary", idTowary));
            sqlParameters.Add(new SqlParameter(@"@idMagazyny", idMagazyny));

            try
            {
                id = (int)db.ExecuteScalar(sqlCommand, sqlParameters);
                //db.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                //db.Dispose();
            }

            return id;
        }

        public static int GenerateBOHeader(Database db, DateTime dataOperacji, DateTime dataWystawienia, int idMagazyny, string numer, string numerporzadkowy, string dataString)
        {
            //INSERT
            //INTO DokumentyMagazynowe
            //(dataOperacji, dataWystawienia, idMagazyny, idPracownicy, idPracownicyUtworzyl,
            //numer, numerPorzadkowy,
            //poleDefiniowalne1, poleDefiniowalne1Data, poleDefiniowalne1Typ, poleDefiniowalne2, poleDefiniowalne2Data, poleDefiniowalne2Typ, poleDefiniowalne3, poleDefiniowalne3Data, poleDefiniowalne3Typ,
            //przychodowy, rozchodowy, typ, uwagi, wystawiony)
            //VALUES
            //('2025/09/30', '2025/10/02', 1, 1, 1,
            //'4/BO/MG/10/25', '0001092510000004',
            //'', null, 0, '', null, 0, '', null, 0,
            //1, 0, 'BO', '', 1)
            int id = 0;
            string sqlQuery = @"insert into DokumentyMagazynowe " +
                       @"(dataOperacji, dataWystawienia, idMagazyny, idPracownicy, idPracownicyUtworzyl, " +
                       @"numer, numerPorzadkowy, "+
                       @"poleDefiniowalne1, poleDefiniowalne1Data, poleDefiniowalne1Typ, poleDefiniowalne2, poleDefiniowalne2Data, poleDefiniowalne2Typ, poleDefiniowalne3, poleDefiniowalne3Data, poleDefiniowalne3Typ, " + 
                       @"przychodowy, rozchodowy, typ, uwagi, wystawiony) " +
                       @"values(@dataOperacji, @dataWystawienia, @idMagazyny, 1, 1, "+
                       @"@numer, @numerporzadkowy, " +
                       @"'', null, 0, '', null, 0, '', null, 0, " + 
                       @"1, 0, 'BO', @dataString, 1);" + 
                       @"SELECT CAST(SCOPE_IDENTITY() as INT);";

            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter(@"@dataOperacji", dataOperacji));
            sqlParameters.Add(new SqlParameter(@"@dataWystawienia", dataWystawienia));
            sqlParameters.Add(new SqlParameter(@"@idMagazyny", idMagazyny));
            sqlParameters.Add(new SqlParameter(@"@numer", numer));
            sqlParameters.Add(new SqlParameter(@"@numerporzadkowy", numerporzadkowy));
            sqlParameters.Add(new SqlParameter(@"@dataString", dataString));
            try
            {
                id = (int)db.ExecuteScalar(sqlQuery, sqlParameters);
            }
            catch (Exception ex)
            {
                //_Db.Dispose();
            }

            return id;
        }

        public static int GenerateBOPosition(Database db, decimal cenaNetto, int idDokumentyMagazynowe, int idJednostkiMiary, int idLokalizacje, int idTowary, decimal ilosc, string jednostkaNazwa, decimal vat)
        {
            //INSERT
            //INTO TowaryDokumentowMagazynowych
            //(bazowaCenaZakupu, cenaNetto, drukujOpis, idDokumentyMagazynowe,
            //idJednostkiMiary, idLokalizacje, idStanyMagazynowe, idTowary,
            //ilosc, jednostkaCena, jednostkaIlosc, jednostkaMnoznik, jednostkaNazwa, jednostkaWartoscBrutto, jednostkaWartoscNetto, kodDatyProdukcji, opis, vat)
            //VALUES(250.01, 250.01, 0, 13740,
            //1, 1, null, 6113,
            //2, 250.01, 2, 1, 'szt.', 0, 500.02, '', '', 23)

            int id = 0;
            string sqlQuery = @"insert into TowaryDokumentowMagazynowych " +
                       @"(bazowaCenaZakupu, cenaNetto, drukujOpis, idDokumentyMagazynowe, " +
                       @"idJednostkiMiary, idLokalizacje, idStanyMagazynowe, idTowary, " +
                       @"ilosc, jednostkaCena, jednostkaIlosc, jednostkaMnoznik, jednostkaNazwa, jednostkaWartoscBrutto, jednostkaWartoscNetto, kodDatyProdukcji, opis, vat) " +
                       @"values(@cenaNetto, @cenaNetto, 0, @idDokumentyMagazynowe, " +
                       @"@idJednostkiMiary, @idLokalizacje, NULL, @idTowary, " +
                       @"@ilosc, @cenaNetto, @ilosc, 1, @jednostkaNazwa, 0, (@ilosc * @cenaNetto), '', '',  @vat);" +
                       @"SELECT CAST(SCOPE_IDENTITY() as INT);";

            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter(@"@cenaNetto", cenaNetto));
            sqlParameters.Add(new SqlParameter(@"@idDokumentyMagazynowe", idDokumentyMagazynowe));
            sqlParameters.Add(new SqlParameter(@"@idJednostkiMiary", idJednostkiMiary));
            sqlParameters.Add(new SqlParameter(@"@idLokalizacje", idLokalizacje));
            sqlParameters.Add(new SqlParameter(@"@idTowary", idTowary));
            sqlParameters.Add(new SqlParameter(@"@ilosc", ilosc));
            sqlParameters.Add(new SqlParameter(@"@jednostkaNazwa", jednostkaNazwa));
            sqlParameters.Add(new SqlParameter(@"@vat", vat));
            try
            {
                id = (int)db.ExecuteScalar(sqlQuery, sqlParameters);
            }
            catch (Exception ex)
            {
                //_Db.Dispose();
            }

            return id;
        }

    }
}
