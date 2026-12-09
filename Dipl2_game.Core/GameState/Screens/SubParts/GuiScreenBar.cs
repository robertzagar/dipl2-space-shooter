using System;
using Microsoft.Xna.Framework;

namespace Dipl2
{
    public class GuiScreenBar
    {
        public Rectangle position;
        public int maxValue;
        public int value;

        public Rectangle currentPosition;

        public GuiScreenBar()
        { }

        public GuiScreenBar(Rectangle newPosition, int newMax, int newValue)
        {
            position = newPosition;
            currentPosition = new Rectangle(position.X+7, position.Y+3, position.Width - 14, position.Height-10 );
            maxValue = newMax;
            value = newValue;
        }

        public void Update()
        {
            int x;
            if (value == 0)
                x = 0;
            else
            {
                float tmp = (float)value / (float)maxValue;
                x = (int)((position.Width - 16) * tmp);
            }
            currentPosition.Width = x;
        }


    }
}
