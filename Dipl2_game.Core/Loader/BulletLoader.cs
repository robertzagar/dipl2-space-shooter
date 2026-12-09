using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Xna.Framework.Graphics;

namespace Dipl2
{
    public class BulletLoader : EntityLoader
    {
        private Dictionary<String, Bullet> data;

        public BulletLoader()
        {
            data = new Dictionary<string, Bullet>();
            LoadAll();
        }

        public Bullet GetData(String name)
        {
            return data[name];
        }

        private void LoadAll()
        {
            foreach (string file in AssetHelper.EnumerateFiles(Constants.dataDir + "/Bullets", "*.xml"))
            {
                XmlDocument xmlDocument = AssetHelper.LoadXml(file);
                Bullet newBullet = new Bullet();

                newBullet.Name = Convert.ToString(Get(xmlDocument, "name"));
                newBullet.Type = Convert.ToString(Get(xmlDocument, "type"));
                newBullet.FireSound = Convert.ToString(Get(xmlDocument, "firesound"));
                newBullet.HitSound = Convert.ToString(Get(xmlDocument, "hitsound"));
                newBullet.FireAnimation = Convert.ToString(Get(xmlDocument, "fireanimation"));
                newBullet.HitAnimation = Convert.ToString(Get(xmlDocument, "hitanimation"));

                newBullet.Damage = Convert.ToInt32(Get(xmlDocument, "damage"));
                newBullet.DamageGain = Convert.ToInt32(Get(xmlDocument, "damagegain"));
                newBullet.Animation = Convert.ToString(Get(xmlDocument, "animation"));

                newBullet.MaxSpeed = Convert.ToSingle(Get(xmlDocument, "speed"));
                newBullet.RateOfFire = Convert.ToSingle(Get(xmlDocument, "rateoffire"));
                newBullet.RateOfFireGain = Convert.ToSingle(Get(xmlDocument, "rateoffiregain"));

                newBullet.IsAnimated = Convert.ToBoolean(Get(xmlDocument, "isanimated"));

                Texture2D bulletTexture = AssetHelper.LoadTexture(Constants.dataDir + "/Bullets/" + newBullet.Name + ".png");

                data.Add(newBullet.Name, newBullet);
                graphics.Add(newBullet.Name, bulletTexture);
            }
        }
    }
}
