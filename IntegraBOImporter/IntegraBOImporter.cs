using CsvHelper;
using CsvHelper.Configuration;
using IntegraBOImporter.Classes;
using IntegraBOImporter.Data;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace IntegraBOImporter
{
    public partial class IntegraBOImporter : Form
    {
        public IntegraBOImporter()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Database _DB = new Database(Tools.BuildIntegraConnectionString(textboxServer.Text, textboxDB.Text));
            int idMagazyny = 0;
            int lastNumber = 0;
            string magazyn = "MG";
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            DialogResult odr = openFileDialog1.ShowDialog();
            var csvConfig = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                MissingFieldFound = null,
                HasHeaderRecord = true,
                BadDataFound = null,
                HeaderValidated = null,
                DetectDelimiter = true,
                DetectDelimiterValues = new[] { ";" }
            };

            if (odr == DialogResult.OK)
            {
                string folder = Path.GetDirectoryName(openFileDialog1.FileName);

                List<PozycjaImport> Pozycje = new List<PozycjaImport>();
                try
                {
                    using (var reader = new StreamReader(openFileDialog1.FileName, Encoding.GetEncoding(1250)))
                    using (CsvReader csv = new CsvReader(reader, csvConfig))
                    {
                        csv.Read();
                        csv.ReadHeader();
                        while (csv.Read())
                        {
                            PozycjaImport po = new PozycjaImport();
                            po.SymbolMagazynu = csv.GetField(0);
                            po.NumerKatalogowyTowaru = csv.GetField(1);
                            po.NazwaTowaru = csv.GetField(2);
                            po.Ilosc = csv.GetField(3);
                            po.Jm = csv.GetField(4);
                            po.CenaZakupuNetto = csv.GetField(5);
                            po.CenaSprzedazyNetto = csv.GetField(6);
                            po.StawkaVat = csv.GetField(7);
                            po.PKWiU = csv.GetField(8);
                            po.Indeks = csv.GetField(9);
                            po.GrupaGlownaTowaru = csv.GetField(10);
                            po.Podgrupa1Towaru = csv.GetField(11);
                            po.Podgrupa2Towaru = csv.GetField(12);
                            po.OpisTowaruPodstawowy = csv.GetField(13);
                            po.Uwagi = csv.GetField(14);
                            po.Dostawca = csv.GetField(15);
                            po.Producent = csv.GetField(16);
                            po.DataDostawy = csv.GetField(17);

                            Pozycje.Add(po);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                magazyn = Pozycje.First().SymbolMagazynu;
                idMagazyny = DbLogic.GetIdMagazyny(_DB, magazyn);
                
                var datyDostaw = Pozycje.GroupBy(poz => poz.DataDostawy).OrderBy(poz => poz.Key);

                Dictionary<string, List<PozycjaImport>> listyDatDostaw = datyDostaw.ToDictionary(p => p.Key, p => p.ToList());
                
                try
                {
                    foreach (var data in listyDatDostaw)
                    {
                        
                        int idBO = 0;
                        string key = data.Key;
                        List<PozycjaImport> towaryPozycje = data.Value;
                        DateTime dataBO = Tools.ConvertToDatetime(key);
                        int month = Convert.ToInt32(dataBO.ToString("MM"));
                        int year = Convert.ToInt32(dataBO.ToString("yy"));
                        //int ostatniNumer = DbLogic.GetLastBONumber(_DB, )
                        using (Database db = new Database(Tools.BuildIntegraConnectionString(textboxServer.Text, textboxDB.Text)))
                        {
                            lastNumber = DbLogic.GetLastBONumber(db, idMagazyny, year);
                        }

                        idBO = DbLogic.GenerateBOHeader(_DB, dataBO, dataBO, idMagazyny, Tools.GenerujNumerBO(magazyn, month, year, lastNumber, false), Tools.GenerujNumerPorzadkowyBO(idMagazyny, month, year, lastNumber), key);
                        foreach (PozycjaImport towar in towaryPozycje)
                        {
                            int idTowary = -1;
                            int idJM = -1;
                            int idLokalizacje = -1;

                            using (Database db = new Database(Tools.BuildIntegraConnectionString(textboxServer.Text, textboxDB.Text)))
                            {
                                idTowary = DbLogic.GetIdTowary(db, towar.NumerKatalogowyTowaru);
                            }
                            using (Database db = new Database(Tools.BuildIntegraConnectionString(textboxServer.Text, textboxDB.Text)))
                            {
                                idJM = DbLogic.GetIdJednoskaMiaryByIdTowary(db, idTowary);
                            }
                            using (Database db = new Database(Tools.BuildIntegraConnectionString(textboxServer.Text, textboxDB.Text)))
                            {
                                idLokalizacje = DbLogic.GetIdLokalizacje(db, idTowary, idMagazyny);
                            }
                            using (Database db = new Database(Tools.BuildIntegraConnectionString(textboxServer.Text, textboxDB.Text)))
                            {
                                DbLogic.GenerateBOPosition(db, Convert.ToDecimal(towar.CenaZakupuNetto), idBO, idJM, idLokalizacje, idTowary, Convert.ToDecimal(towar.Ilosc), towar.Jm, Convert.ToDecimal(towar.StawkaVat));
                            }
                        }
                    }

                    //using (var writer = new StreamWriter(folder + @"\Arval" + DateTime.Now.ToString("yyyyMMdd") + @"_integra_utf.csv", false, Encoding.UTF8))
                    //using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
                    //{
                    //    csv.Configuration.Delimiter = @";";
                    //    csv.WriteRecords(pojazdyIntegra);
                    //}
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    MessageBox.Show("Konwersja zakoñczona.");
                }
            }
        }
    }
}
