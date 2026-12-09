using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Xna.Framework.Graphics;

namespace Dipl2
{
    public class ShipLoader : EntityLoader
    {
        private Dictionary<String, Ship> data;

        public ShipLoader()
        {
            data = new Dictionary<string, Ship>();
            LoadAll();
        }

        public Ship GetData(String name)
        {
            return data[name];
        }

        private void LoadAll()
        {
            foreach (string file in AssetHelper.EnumerateFiles(Constants.dataDir + "/Ships", "*.xml"))
            {
                XmlDocument xmlDocument = AssetHelper.LoadXml(file);
                Ship newShip = new Ship();

                newShip.Name = Convert.ToString(Get(xmlDocument, "name"));
                newShip.Type = Convert.ToString(Get(xmlDocument, "type"));
                newShip.Bullet = Convert.ToString(Get(xmlDocument, "bullet"));
                newShip.BulletLevel = Convert.ToInt32(Get(xmlDocument, "bulletlevel"));
                newShip.ExhaustAnimation = Convert.ToString(Get(xmlDocument, "exhaustanimation"));
                newShip.ExplosionAnimation = Convert.ToString(Get(xmlDocument, "explosionanimation"));
                newShip.Ai = Convert.ToString(Get(xmlDocument, "ai"));

                newShip.Hull = Convert.ToInt32(Get(xmlDocument, "hull"));
                newShip.Armor = Convert.ToInt32(Get(xmlDocument, "armor"));
                newShip.Shield = Convert.ToInt32(Get(xmlDocument, "shield"));
                newShip.Animation = Convert.ToString(Get(xmlDocument, "animation"));

                newShip.MaxSpeed = Convert.ToSingle(Get(xmlDocument, "speed"));
                newShip.IsAnimated = Convert.ToBoolean(Get(xmlDocument, "isanimated"));

                Texture2D shipTexture = AssetHelper.LoadTexture(Constants.dataDir + "/Ships/" + newShip.Name + ".png");

                data.Add(newShip.Name, newShip);
                graphics.Add(newShip.Name, shipTexture);
            }
        }
    }
}
