using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Dipl2
{
    public class BackgroundScreenRenderer : Microsoft.Xna.Framework.DrawableGameComponent
    {
        SpriteBatch spriteBatch;
        public List<BackgroundScreen> screens;

        public BackgroundScreenRenderer(Game game)
            : base(game)
        {
            screens = new List<BackgroundScreen>();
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
            spriteBatch.Begin();
            foreach (BackgroundScreen screen in screens)
            {
                spriteBatch.Draw(Globals.loader.naslovnaOzadje1, Constants.fullscreenRectangle,
                                 new Color(screen.TransitionAlpha, screen.TransitionAlpha, screen.TransitionAlpha));
            }
            spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}
