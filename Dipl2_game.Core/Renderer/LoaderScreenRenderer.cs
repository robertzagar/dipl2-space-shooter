using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;

namespace Dipl2
{
    public class LoaderScreenRenderer : Microsoft.Xna.Framework.DrawableGameComponent
    {
        SpriteBatch spriteBatch;
        public List<LoaderScreen> screens;
        ContentManager content;

        Texture2D backroundTex;
        Texture2D barTex;
        uint[] texData;
        Color barColor;
        Color barBackgroundColor;
        int barBackgroundExpand;

        public LoaderScreenRenderer(Game game)
            : base(game)
        {
            game.Content = new CrossPlatformContentManager(game.Services, "Content");
            content = game.Content;
            screens = new List<LoaderScreen>();
        }

        public override void Initialize()
        {

            base.Initialize();
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);

            backroundTex = content.Load<Texture2D>("Teksture/LoadingScreen/nalagalnik");
            barTex = new Texture2D(GraphicsDevice, 1, 1);
            uint[] texData = { 0xffffffff };
            barTex.SetData<uint>(texData);
            barColor = Color.DarkRed;
            barBackgroundColor = Color.DarkGray;
            barBackgroundExpand = 2;
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
        }

        public override void Draw(GameTime gameTime)
        {
            foreach (LoaderScreen screen in screens)
            {
                spriteBatch.Begin();

                spriteBatch.Draw(backroundTex, Constants.fullscreenRectangle,
                                 new Color(screen.TransitionAlpha, screen.TransitionAlpha, screen.TransitionAlpha));

                Rectangle barBackground = screen.loadingBarPosition;
                barBackground.Inflate(barBackgroundExpand, barBackgroundExpand);
                spriteBatch.Draw(barTex, barBackground, barBackgroundColor);

                Rectangle bar = screen.loadingBarPosition;
                float completeness = screen.enumerator.Current;
                bar.Width = (int)(screen.loadingBarPosition.Width * completeness);

                spriteBatch.Draw(barTex, bar, barColor);

                spriteBatch.End();
            }

            base.Draw(gameTime);
        }
    }
}
