using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;

namespace Dipl2
{
    public class LevelLoader : ObjectLoader
    {
        private Dictionary<String, Level> data;

        public LevelLoader()
        {
            data = new Dictionary<string, Level>();
            LoadAll();
        }

        public Level GetData(String name)
        {
            return data[name];
        }

        public int Count()
        {
            return data.Count();
        }

        private void LoadAll()
        {
            foreach (string file in AssetHelper.EnumerateFiles(Constants.dataDir + "/Levels", "*.xml"))
            {
                XmlDocument xmlDocument = AssetHelper.LoadXml(file);
                Level newLevel = new Level();

                newLevel.name = Convert.ToString(Get(xmlDocument, "name"));
                newLevel.boss = Convert.ToString(Get(xmlDocument, "boss"));
                newLevel.waves = Convert.ToInt32(Get(xmlDocument, "waves"));

                XmlNodeList nodeList = xmlDocument.GetElementsByTagName("shipname");
                XmlNodeList nodeList2 = xmlDocument.GetElementsByTagName("composition");
                for (int _i = 0; _i < nodeList.Count; ++_i)
                {
                    newLevel.allowedShips.Add(nodeList[_i].InnerText);
                    newLevel.shipComposition.Add(nodeList[_i].InnerText, Convert.ToSingle(nodeList2[_i].InnerText));
                }

                data.Add(newLevel.name, newLevel);
            }
        }
    }
}
