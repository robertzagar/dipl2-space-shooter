using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Xna.Framework.Graphics;

namespace Dipl2
{
    public class PowerUpLoader : EntityLoader
    {
        private List<PowerUp> data;

        public PowerUpLoader()
        {
            data = new List<PowerUp>();
            LoadAll();
        }

        public List<PowerUp> GetData()
        {
            return data;
        }

        private void LoadAll()
        {
            foreach (string file in AssetHelper.EnumerateFiles(Constants.dataDir + "/PowerUps", "*.xml"))
            {
                XmlDocument xmlDocument = AssetHelper.LoadXml(file);
                PowerUp newPowerUp = new PowerUp();

                newPowerUp.Name = Convert.ToString(Get(xmlDocument, "name"));
                newPowerUp.Chance = Convert.ToInt32(Get(xmlDocument, "chance"));

                newPowerUp.Bullet = Convert.ToString(Get(xmlDocument, "bullet"));
                newPowerUp.PickUpSound = Convert.ToString(Get(xmlDocument, "sound"));
                newPowerUp.OnUseAnimation = Convert.ToString(Get(xmlDocument, "useanimation"));

                newPowerUp.Hull = Convert.ToInt32(Get(xmlDocument, "hull"));
                newPowerUp.Armor = Convert.ToInt32(Get(xmlDocument, "armor"));
                newPowerUp.Shield = Convert.ToInt32(Get(xmlDocument, "shield"));
                newPowerUp.WeaponLevel = Convert.ToInt32(Get(xmlDocument, "weaponlevel"));
                newPowerUp.DamageToAI = Convert.ToInt32(Get(xmlDocument, "damagetoai"));
                newPowerUp.DamageToPlayer = Convert.ToInt32(Get(xmlDocument, "damagetoplayer"));

                newPowerUp.Animation = Convert.ToString(Get(xmlDocument, "animation"));
                newPowerUp.IsAnimated = Convert.ToBoolean(Get(xmlDocument, "isanimated"));

                Texture2D powerUpTexture = AssetHelper.LoadTexture(Constants.dataDir + "/PowerUps/" + newPowerUp.Name + ".png");

                data.Add(newPowerUp);
                graphics.Add(newPowerUp.Name, powerUpTexture);
            }
        }
    }
}
