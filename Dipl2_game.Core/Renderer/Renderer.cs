using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Dipl2
{
    public class Renderer : Microsoft.Xna.Framework.DrawableGameComponent
    {
        public static GraphicsDeviceManager graphics;
        SpriteBatch spriteBatch;
        public static ContentManager content;
        AnimationSystem animationSystem;
        ScreenRenderer screenRenderer;

        private static RenderTarget2D virtualTarget;
        private static Rectangle destinationRect;

        public Renderer(Game game)
            : base(game)
        {
            DrawOrder = -100;

            animationSystem = new AnimationSystem(game);
            animationSystem.DrawOrder = 4;
            animationSystem.Visible = false;
            Game.Components.Add(animationSystem);

            screenRenderer = new ScreenRenderer(game);
            Game.Components.Add(screenRenderer);

            Game.Components.Add(new VirtualScreenPresenter(game));

            graphics = new GraphicsDeviceManager(game);
            graphics.GraphicsProfile = GraphicsProfile.HiDef;
            game.Content = new CrossPlatformContentManager(game.Services, "Content");
            content = game.Content;
        }

        public override void Initialize()
        {
            if (!OperatingSystem.IsAndroid())
            {
                graphics.PreferredBackBufferWidth = (int)Constants.viewport.X;
                graphics.PreferredBackBufferHeight = (int)Constants.viewport.Y;
                graphics.IsFullScreen = Constants.fullScreen;
                graphics.ApplyChanges();
            }

            Globals.GameStateChanged += SwitchActiveComponents;
            base.Initialize();
        }

        public static void ApplyGraphicSettings()
        {
            if (!OperatingSystem.IsAndroid())
            {
                graphics.PreferredBackBufferWidth = (int)Constants.viewport.X;
                graphics.PreferredBackBufferHeight = (int)Constants.viewport.Y;
                graphics.IsFullScreen = Constants.fullScreen;
                graphics.ApplyChanges();
            }
        }

        public static Vector2 ScreenToVirtual(Vector2 screenPos)
        {
            if (destinationRect.Width <= 0 || destinationRect.Height <= 0)
                return screenPos;

            float x = (screenPos.X - destinationRect.X) * (Constants.viewport.X / destinationRect.Width);
            float y = (screenPos.Y - destinationRect.Y) * (Constants.viewport.Y / destinationRect.Height);
            return new Vector2(x, y);
        }

        public void SwitchActiveComponents(object sender, GlobalEventArgs eventArgs)
        {
            if (eventArgs.status == "stopped")
            {
                animationSystem.Clean();
                animationSystem.Visible = false;
                animationSystem.Enabled = false;
            }
            else if (eventArgs.status == "paused")
            {
                animationSystem.Visible = true;
                animationSystem.Enabled = false;
            }
            else if (eventArgs.status == "running")
            {
                animationSystem.Visible = true;
                animationSystem.Enabled = true;
            }
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);
            virtualTarget = new RenderTarget2D(GraphicsDevice, (int)Constants.viewport.X, (int)Constants.viewport.Y);
        }

        public override void Draw(GameTime gameTime)
        {
            GraphicsDevice.SetRenderTarget(virtualTarget);
            GraphicsDevice.Clear(Color.Black);
            base.Draw(gameTime);
        }

        private class VirtualScreenPresenter : DrawableGameComponent
        {
            private SpriteBatch presenterBatch;

            public VirtualScreenPresenter(Game game) : base(game)
            {
                DrawOrder = 1000;
            }

            protected override void LoadContent()
            {
                presenterBatch = new SpriteBatch(GraphicsDevice);
            }

            public override void Draw(GameTime gameTime)
            {
                GraphicsDevice.SetRenderTarget(null);
                GraphicsDevice.Clear(Color.Black);

                int screenW = Math.Max(GraphicsDevice.Viewport.Width, GraphicsDevice.PresentationParameters.BackBufferWidth);
                int screenH = Math.Max(GraphicsDevice.Viewport.Height, GraphicsDevice.PresentationParameters.BackBufferHeight);
                destinationRect = new Rectangle(0, 0, screenW, screenH);

                presenterBatch.Begin(SpriteSortMode.Immediate, BlendState.Opaque, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone);
                presenterBatch.Draw(virtualTarget, destinationRect, Color.White);
                presenterBatch.End();
            }
        }
    }
}
