using System;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace Dipl2
{
    public class ParallaxBackground : GameScreen
    {
        public List<ParallaxSet> backgrounds;

        public ParallaxBackground()
        {
            backgrounds = new List<ParallaxSet>();
            backgrounds.Add(new ParallaxSet("distantStars", 0, 10));
            backgrounds.Add(new ParallaxSet("nebula", 0, 20));
            backgrounds.Add(new ParallaxSet("closeStars", 0, 50));
            TransitionOnTime = TimeSpan.FromSeconds(0.5);
            TransitionOffTime = TimeSpan.FromSeconds(0.5);
        }

        public override void Update(GameTime gameTime, bool otherScreenHasFocus,
                                                       bool coveredByOtherScreen)
        {
            foreach (ParallaxSet ps in backgrounds)
            {
                ps.pixelAccumulator = ps.pixelAccumulator + ((double)ps.pixelsPerSecond * gameTime.ElapsedGameTime.TotalSeconds);
                if (ps.pixelAccumulator >= 1d)
                {
                    ps.pixelAccumulator -= 1d;
                    ps.offset++;
                }
                if (ps.offset > Constants.viewport.X)
                    ps.offset = (int)Constants.viewport.X - ps.offset;
            }
            base.Update(gameTime, otherScreenHasFocus, false);
        }

        public class ParallaxSet
        {
            public String name;
            public int offset;
            public double pixelAccumulator = 0d;
            public int pixelsPerSecond;

            public ParallaxSet(String newName, int newOffset, int newPixelsPerSecond)
            {
                name = newName;
                offset = newOffset;
                pixelsPerSecond = newPixelsPerSecond;
            }
        }
    }
}
