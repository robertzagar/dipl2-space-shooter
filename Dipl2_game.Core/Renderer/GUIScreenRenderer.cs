using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Dipl2
{
    public class GUIScreenRenderer : Microsoft.Xna.Framework.DrawableGameComponent
    {        
        SpriteBatch spriteBatch;
        public List<GUIScreen> screens;

        public GUIScreenRenderer(Game game)
            : base(game)
        {
            screens = new List<GUIScreen>();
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
            foreach (GUIScreen screen in screens)
            {
                spriteBatch.Begin();

                if (screen.message != "")
                {
                    Vector2 position = new Vector2(Constants.viewport.X / 2 - (Globals.loader.font[1].MeasureString(screen.message).X / 2), Constants.viewport.Y / 2);

                    spriteBatch.DrawString(Globals.loader.font[1], screen.message, position, Color.White);

                }


                RenderGuiScreenBar(screen.hpBar, Color.LightGray);
                RenderGuiScreenBar(screen.apBar, Color.Orange);
                RenderGuiScreenBar(screen.spBar, Color.Blue);

                RenderGuiScreenLabel(screen.scoreLabel, Globals.loader.font[1], Color.Olive);
                RenderGuiScreenLabel(screen.dolarSignLabel, Globals.loader.font[1], Color.Green);
                RenderGuiScreenLabel(screen.levelWaveLabel, Globals.loader.font[0], Color.Aquamarine);

                RenderWeaponPanel(screen.weaponStatusDisplay);

                spriteBatch.End();
            }
            base.Draw(gameTime);
        }

        private void RenderGuiScreenBar(GuiScreenBar bar, Color color)
        {
            spriteBatch.Draw(Globals.loader.blankTexture, bar.currentPosition, color);
            spriteBatch.Draw(Globals.loader.bar, bar.position, Color.White);
        }

        private void RenderGuiScreenLabel(GuiScreenLabel label, SpriteFont font, Color color)
        {
            Vector2 adjustedPosition = new Vector2(label.position.X - (font.MeasureString(label.text).X / 2), label.position.Y);
            label.adjustment = (int)adjustedPosition.X;
            spriteBatch.Draw(Globals.loader.labelBackground, new Rectangle((int)adjustedPosition.X + 5, (int)label.position.Y + 5, (int)font.MeasureString(label.text).X - 5, font.LineSpacing - 5), Color.White);
            spriteBatch.DrawString(font, label.text, adjustedPosition, color);
        }

        private void RenderWeaponPanel(GuiWeaponStatus weaponPanel)
        {
            Vector2 position = new Vector2(Constants.viewport.X - 410, Constants.viewport.Y - 44);
            spriteBatch.Draw(Globals.loader.weaponStatusDisplayBackground, position, Color.White);
            spriteBatch.Draw(Globals.loader.powerUp.GetTexture(weaponPanel.currentWeapon), new Vector2(position.X + 13, position.Y + 5), Color.White);
            for (int i = 0; i < Globals.loader.player.GetData().BulletLevel; i++)
            {
                spriteBatch.Draw(Globals.loader.powerUp.GetTexture("weaponLevel"), new Vector2(position.X + 48 + 4 + (i * 32), position.Y + 5), Color.White);
            }
        }
    }
}
