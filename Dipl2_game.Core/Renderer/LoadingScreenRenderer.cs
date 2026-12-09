using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Dipl2
{
    public class LoadingScreenRenderer : Microsoft.Xna.Framework.DrawableGameComponent
    {        
        SpriteBatch spriteBatch;
        public List<LoadingScreen> screens;

        const string message = "Loading...";

        public LoadingScreenRenderer(Game game)
            : base(game)
        {
            screens = new List<LoadingScreen>();
        }

        public override void Initialize()
        {

            base.Initialize();
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
        }

        public override void Draw(GameTime gameTime)
        {
            foreach (LoadingScreen screen in screens)
            {
                if ((screen.ScreenState == ScreenState.Active) &&
                    (screen.ScreenManager.GetScreens().Length == 1))
                {
                    screen.otherScreensAreGone = true;
                }

                if (screen.loadingIsSlow)
                {
                    // Center the text in the viewport.
                    Vector2 textSize = Globals.loader.font[0].MeasureString(message);
                    Vector2 textPosition = (Constants.viewport - textSize) / 2;

                    Color color = Color.White * screen.TransitionAlpha;

                    // Draw the text.
                    spriteBatch.Begin();
                    spriteBatch.DrawString(Globals.loader.font[0], message, textPosition, color);
                    spriteBatch.End();
                }
            }

            base.Draw(gameTime);
        }
    }
}
