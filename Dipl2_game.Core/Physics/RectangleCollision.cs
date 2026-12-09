using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Dipl2
{
    public static class RectangleCollision
    {
        public static Boolean Check(Texture2D tex1, Vector2 pos1, Texture2D tex2, Vector2 pos2)
        {
            Rectangle a = new Rectangle((int)pos1.X, (int)pos1.Y, tex1.Width, tex1.Height);
            Rectangle b = new Rectangle((int)pos2.X, (int)pos2.Y, tex2.Width, tex2.Height);
            return Check(a, b);
        }

        public static Boolean Check(Rectangle a, Texture2D tex2, Vector2 pos2)
        {
            Rectangle b = new Rectangle((int)pos2.X, (int)pos2.Y, tex2.Width, tex2.Height);
            return Check(a, b);
        }

        public static Boolean Check(Rectangle a, Rectangle b)
        {
            if (a.Intersects(b))
                return true;
            else
                return false;
        }
    }
}
