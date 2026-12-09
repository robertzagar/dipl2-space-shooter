using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input.Touch;

namespace Dipl2
{
    public class MenuScreenRenderer : Microsoft.Xna.Framework.DrawableGameComponent
    {
        SpriteBatch spriteBatch;
        public List<MenuScreen> screens;

        float titleScale;
        Vector2 origin;

        public MenuScreenRenderer(Game game)
            : base(game)
        {
            screens = new List<MenuScreen>();
        }

        public override void Initialize()
        {
            bool isTouch = TouchPanel.GetCapabilities().IsConnected;
            titleScale = isTouch ? 3.2f : 1.25f;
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
            if (screens.Count == 0 || Globals.loader == null || Globals.loader.font == null)
            {
                base.Draw(gameTime);
                return;
            }

            bool isTouch = TouchPanel.GetCapabilities().IsConnected;
            float baseScale = isTouch ? 2.8f : 1.0f;
            float spacing = Globals.loader.font[0].LineSpacing * (isTouch ? 3.0f : 1.0f);

            foreach (MenuScreen screen in screens)
            {
                UpdateMenuEntryVerticalLocations(screen, spacing);

                spriteBatch.Begin();

                for (int i = 0; i < screen.menuEntries.Count; i++)
                {
                    MenuEntry menuEntry = screen.menuEntries[i];
                    bool isSelected = screen.IsActive && (i == screen.selectedEntry);
                    RenderMenuEntry(menuEntry, screen, isSelected, gameTime, baseScale);
                }

                float transitionOffset = (float)Math.Pow(screen.TransitionPosition, 2);

                Vector2 titlePosition = new Vector2(Constants.viewport.X / 2, (Constants.viewport.Y / 2) - ((screen.menuEntries.Count * spacing) / 2) - 1.4f * spacing);
                Vector2 titleOrigin = Globals.loader.font[0].MeasureString(screen.menuTitle) / 2;
                Color titleColor = Color.Orange * screen.TransitionAlpha;

                titlePosition.Y -= transitionOffset * 100;

                spriteBatch.DrawString(Globals.loader.font[0], screen.menuTitle, titlePosition, titleColor, 0,
                                       titleOrigin, titleScale, SpriteEffects.None, 0);

                spriteBatch.End();
            }

            base.Draw(gameTime);
        }

        private void RenderMenuEntry(MenuEntry menuEntry, MenuScreen screen, bool isSelected, GameTime gameTime, float baseScale)
        {
            Color color = isSelected ? Color.Yellow : Color.White;

            double time = gameTime.TotalGameTime.TotalSeconds;
            float pulsate = (float)Math.Sin(time * 6) + 1;
            float scale = baseScale * (1 + pulsate * 0.05f * menuEntry.selectionFade);

            color *= screen.TransitionAlpha;

            float transitionOffset = (float)Math.Pow(screen.TransitionPosition, 2);
            Vector2 position = menuEntry.Position;
            position.X = Constants.viewport.X / 2 - ((Globals.loader.font[0].MeasureString(menuEntry.Text).X * scale) / 2);
            if (screen.ScreenState == ScreenState.TransitionOn)
                position.X -= transitionOffset * 256;
            else
                position.X += transitionOffset * 512;

            spriteBatch.DrawString(Globals.loader.font[0], menuEntry.Text, position, color, 0,
                                   origin, scale, SpriteEffects.None, 0);
        }

        private void UpdateMenuEntryVerticalLocations(MenuScreen screen, float spacing)
        {
            Vector2 position = new Vector2(0f, (Constants.viewport.Y / 2) - ((screen.menuEntries.Count * spacing) / 2));

            for (int i = 0; i < screen.menuEntries.Count; i++)
            {
                MenuEntry menuEntry = screen.menuEntries[i];
                menuEntry.Position = position;
                position.Y += spacing;
            }
        }
    }
}
