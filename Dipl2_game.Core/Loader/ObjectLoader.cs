using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using System.Text;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Dipl2
{
    public class ObjectLoader
    {

        public ObjectLoader() {}

        protected String Get(XmlDocument xmlDocument, String elementName)
        {
            return xmlDocument.SelectSingleNode("//" + elementName + "/text()").Value;
        }
    }
}
