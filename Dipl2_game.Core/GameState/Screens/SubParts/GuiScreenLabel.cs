using System;
using Microsoft.Xna.Framework;

namespace Dipl2
{
    public class GuiScreenLabel
    {
        public String text;
        public Vector2 position;
        public int adjustment = 0;

        public GuiScreenLabel() { }

        public GuiScreenLabel(String newText, Vector2 newPosition)
        {
            text = newText;
            position = newPosition;
        }
    }
}
