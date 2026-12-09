using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Dipl2
{
    public class ParallaxBackgroundScreenRenderer : Microsoft.Xna.Framework.DrawableGameComponent
    {
        SpriteBatch spriteBatch;
        public List<ParallaxBackground> screens;

        public ParallaxBackgroundScreenRenderer(Game game)
            : base(game)
        {
            screens = new List<ParallaxBackground>();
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
            spriteBatch.Begin(SpriteSortMode.BackToFront, BlendState.Additive);
            foreach (ParallaxBackground screen in screens)
            {
                foreach (ParallaxBackground.ParallaxSet background in screen.backgrounds)
                {
                    Rectangle fullScreenWithOffset = new Rectangle(0 - background.offset, 0, (int)Constants.viewport.X, (int)Constants.viewport.Y);
                    Rectangle next = new Rectangle((int)Constants.viewport.X - background.offset, 0, (int)Constants.viewport.X, (int)Constants.viewport.Y);
                    spriteBatch.Draw(Globals.loader.GetTexture(background.name), fullScreenWithOffset, Color.White);
                    spriteBatch.Draw(Globals.loader.GetTexture(background.name), next, Color.White);
                }
            }
            spriteBatch.End();

            base.Draw(gameTime);
        }
    }


}
