using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Dipl2
{
    public class EntityLoader:ObjectLoader
    {
        protected Dictionary<String, Texture2D> graphics;

        public EntityLoader()
        {
            graphics = new Dictionary<string, Texture2D>();
        }

        public Texture2D GetTexture(String name)
        {
            return graphics[name];
        }
    }
}
