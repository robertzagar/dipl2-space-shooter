using System;
using System.Linq;
using Microsoft.Xna.Framework.Media;

namespace Dipl2
{
    class Music
    {
        private bool musicFailed = false;

        // todo:possibly link to events for main gameplay loop managing
        public void Update()
        {
            if (musicFailed)
                return;

            if (MediaPlayer.State != MediaState.Playing && !(Scene.screens.First() is LoaderScreen))
            {
                try
                {
                    if (!Globals.gameIsRunning)
                    {
                        int song = Globals.random.Next(0, Globals.loader.music.GetMax("menus"));
                        MediaPlayer.Play(Globals.loader.music.GetSong("menus" + song));
                    }
                    else
                    {
                        int song = Globals.random.Next(0, Globals.loader.music.GetMax("battle"));
                        MediaPlayer.Play(Globals.loader.music.GetSong("battle" + song));
                    }
                }
                catch
                {
                    musicFailed = true;
                }
            }
        }
    }
}
