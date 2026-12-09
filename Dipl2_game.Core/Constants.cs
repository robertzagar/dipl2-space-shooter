using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Dipl2
{
    static class Constants
    {
        // screen resolution, for calculating drawing positions
        public static Vector2 viewport = new Vector2(1680, 1050);
        // full screen
        public static Boolean fullScreen = false;
        // sound volume
        public static float volume = 1.0f;
        // rectangle for drawing images to full screen, like background image
        public static Rectangle fullscreenRectangle = new Rectangle(0, 0, (int)viewport.X, (int)viewport.Y);
        // rectangle for OnScreenCheck
        public static Rectangle onScreenRectangle = new Rectangle(-150, -100, (int)viewport.X + 300, (int)viewport.Y + 200);
        // path to data directory
        public static String dataDir = @"Content\Data";
        // path to autosave file
        public static String saveDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + @"\dipl2";
        public static String saveFilename = @"save.dat";
        public static String highscoreFilename = @"high.dat";
    }
}
