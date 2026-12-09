using System;
using System.Xml;
using Microsoft.Xna.Framework.Graphics;

namespace Dipl2
{
    public class PlayerShipLoader : ObjectLoader
    {
        private PlayerShip playerShip;
        private Texture2D texture;

        public PlayerShipLoader()
        {
            LoadAll();
        }

        public PlayerShip GetData()
        {
            return playerShip;
        }

        public Texture2D GetTexture()
        {
            return texture;
        }

        private void LoadAll()
        {
            XmlDocument xmlDocument = AssetHelper.LoadXml(Constants.dataDir + "/PlayerShip/playerShip.xml");
            PlayerShip newPlayerShip = new PlayerShip();

            newPlayerShip.Name = Convert.ToString(Get(xmlDocument, "name"));
            newPlayerShip.Bullet = Convert.ToString(Get(xmlDocument, "bullet"));
            newPlayerShip.ExhaustAnimation = Convert.ToString(Get(xmlDocument, "exhaustanimation"));

            newPlayerShip.MaxHull = Convert.ToInt32(Get(xmlDocument, "hull"));
            newPlayerShip.MaxArmor = Convert.ToInt32(Get(xmlDocument, "armor"));
            newPlayerShip.MaxShield = Convert.ToInt32(Get(xmlDocument, "shield"));
            newPlayerShip.Animation = Convert.ToString(Get(xmlDocument, "animation"));

            newPlayerShip.MaxSpeed = Convert.ToSingle(Get(xmlDocument, "speed"));
            newPlayerShip.IsAnimated = Convert.ToBoolean(Get(xmlDocument, "isanimated"));

            Texture2D shipTexture = AssetHelper.LoadTexture(Constants.dataDir + "/PlayerShip/playerShip.png");

            playerShip = newPlayerShip;
            texture = shipTexture;
        }
    }
}
