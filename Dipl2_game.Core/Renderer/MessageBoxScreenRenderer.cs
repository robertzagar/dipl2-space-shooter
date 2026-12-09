using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Dipl2
{
    public class MessageBoxScreenRenderer : Microsoft.Xna.Framework.DrawableGameComponent
    {
        SpriteBatch spriteBatch;
        public List<MessageBoxScreen> screens;

        const int hPad = 32;
        const int vPad = 16;

        public MessageBoxScreenRenderer(Game game)
            : base(game)
        {
            screens = new List<MessageBoxScreen>();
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
            foreach (MessageBoxScreen screen in screens)
            {
                // Darken down any other screens that were drawn beneath the popup.
                spriteBatch.Begin();
                spriteBatch.Draw(Globals.loader.blankTexture,
                 Constants.fullscreenRectangle,
                 Color.Black * (screen.TransitionAlpha * 2 / 3));
                spriteBatch.End();

                // Center the message text in the viewport.
                Vector2 textSize = Globals.loader.font[0].MeasureString(screen.message);
                Vector2 textPosition = (Constants.viewport - textSize) / 2;

                Rectangle backgroundRectangle = new Rectangle((int)textPosition.X - hPad,
                                                              (int)textPosition.Y - vPad,
                                                              (int)textSize.X + hPad * 2,
                                                              (int)textSize.Y + vPad * 2);

                // Fade the popup alpha during transitions.
                Color color = Color.White * screen.TransitionAlpha;

                spriteBatch.Begin();

                // Draw the background rectangle.
                spriteBatch.Draw(Globals.loader.messageBoxGradient, backgroundRectangle, color);

                // Draw the message box text.
                spriteBatch.DrawString(Globals.loader.font[0], screen.message, textPosition, color);

                spriteBatch.End();
            }

            base.Draw(gameTime);
        }
    }
}
