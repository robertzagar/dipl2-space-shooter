using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Xna.Framework.Graphics;

namespace Dipl2
{
    public class AnimationLoader : EntityLoader
    {
        private Dictionary<String, Animation> data;

        public AnimationLoader()
        {
            data = new Dictionary<string, Animation>();
            LoadAll();
        }

        public Animation GetData(String name)
        {
            return data[name];
        }

        private void LoadAll()
        {
            foreach (string file in AssetHelper.EnumerateFiles(Constants.dataDir + "/Animations", "*.xml"))
            {
                XmlDocument xmlDocument = AssetHelper.LoadXml(file);
                Animation newAnimation = new Animation();

                newAnimation.name = Convert.ToString(Get(xmlDocument, "name"));
                newAnimation.frameCount = Convert.ToInt32(Get(xmlDocument, "animationframes"));
                newAnimation.timePerFrame = 1.0f / Convert.ToSingle(Get(xmlDocument, "framespersecond"));
                newAnimation.loops = Convert.ToBoolean(Get(xmlDocument, "loops"));

                Texture2D animationTexture = AssetHelper.LoadTexture(Constants.dataDir + "/Animations/" + newAnimation.name + ".png");

                data.Add(newAnimation.name, newAnimation);
                graphics.Add(newAnimation.name, animationTexture);
            }
        }
    }
}
