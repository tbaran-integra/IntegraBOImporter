using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace IntegraBOImporter.Data
{
    public class Xml
    {
        private string _xmlData;
        public string xmlData
        {
            get { return _xmlData; }
            set { _xmlData = value; }
        }
        public Xml(string path)
        {
            _xmlData = LoadXmlFile(path);
        }

        public string LoadXmlFile(string path)
        {
            string xmlContent = "";
            XmlDocument doc = new XmlDocument();
            try
            {
                doc.Load(path);
                xmlContent = doc.InnerXml;
            }
            catch (Exception ex)
            {
                //LOG
                Console.WriteLine(ex.Message);
            }
            return xmlContent;
        }

        public T ParseXmlData<T>(string path) where T : new()
        {
            var serializer = new XmlSerializer(typeof(T));
            T dataObject = new T();
            string xmlcontents = LoadXmlFile(path);
            try
            {
                using (var stream = new StringReader(xmlcontents))
                {
                    using (var reader = XmlReader.Create(stream))
                    {
                        dataObject = (T)serializer.Deserialize(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return dataObject;
        }

        public T GetParsedXmlData<T>() where T : new()
        {
            var serializer = new XmlSerializer(typeof(T));
            T dataObject = new T();

            try
            {
                using (var stream = new StringReader(_xmlData))
                {
                    using (var reader = XmlReader.Create(stream))
                    {
                        dataObject = (T)serializer.Deserialize(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return dataObject;
        }

    }
}
