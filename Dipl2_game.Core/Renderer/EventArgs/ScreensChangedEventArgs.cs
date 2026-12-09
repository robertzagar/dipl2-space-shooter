using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Dipl2
{
    public class ScreensChangedEventArgs : EventArgs
    {
        public String type;
        public GameScreen screen; 

        public ScreensChangedEventArgs(String newType, GameScreen newScreen)
        {
            type = newType;
            screen = newScreen;
        }
    }
}
