using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;


namespace Dipl2
{
    public class LoaderScreen : GameScreen
    {
        Loader loader;
        public IEnumerator<float> enumerator;
        public Rectangle loadingBarPosition;

        #region Initialization

        public LoaderScreen()
        {
            loader = new Loader();
            enumerator = loader.GetEnumerator();

            // Size of of the loading bar and position relative to top left of bitmap.
            loadingBarPosition.Width = (int)(Constants.viewport.X * 0.75f); // pixels
            loadingBarPosition.Height = 20;
            loadingBarPosition.X = (int)Constants.viewport.X / 2 - loadingBarPosition.Width / 2;
            loadingBarPosition.Y = (int)Constants.viewport.Y - 100;

            TransitionOnTime = TimeSpan.FromSeconds(0.5);
            TransitionOffTime = TimeSpan.FromSeconds(0.5);
        }

        #endregion

        #region Update


        public new Loader Update(GameTime gameTime, bool otherScreenHasFocus,
                                                       bool coveredByOtherScreen)
        {
            base.Update(gameTime, otherScreenHasFocus, false);

            // enumerator.MoveNext() will load one item and return false when all done.
            bool incomplete = enumerator.MoveNext();
            return incomplete ? null : loader;
        }

        #endregion
    }
}
