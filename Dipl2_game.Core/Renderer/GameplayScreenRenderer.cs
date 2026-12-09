using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Dipl2
{
    public class GameplayScreenRenderer : Microsoft.Xna.Framework.DrawableGameComponent
    {        
        SpriteBatch spriteBatch;
        public List<GameplayScreen> screens;

        public GameplayScreenRenderer(Game game)
            : base(game)
        {
            screens = new List<GameplayScreen>();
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
            foreach (GameplayScreen screen in screens)
            {

                foreach (Entity entity in Scene.listOfEntities)
                {
                    spriteBatch.Begin();
                    if (entity is BulletHoming)
                    {
                        spriteBatch.Draw(Globals.loader.GetTexture(entity), new Rectangle((int)entity.Position.X, (int)entity.Position.Y, Globals.loader.GetTexture(entity).Width, Globals.loader.GetTexture(entity).Height),
                                         new Rectangle(0, 0, Globals.loader.GetTexture(entity).Width, Globals.loader.GetTexture(entity).Height), Color.White,
                                         (float)(Math.Atan2(entity.Direction.Y, entity.Direction.X)), Vector2.Zero, SpriteEffects.None, 0);
                    }
                    else
                        spriteBatch.Draw(Globals.loader.GetTexture(entity), entity.Position, Color.White);
                    spriteBatch.End();

                    spriteBatch.Begin(SpriteSortMode.BackToFront, BlendState.Additive);
                    if (entity is Ship)
                    {
                        Ship ship = (Ship)entity;
                        if (ship.Shield > 0)
                        {
                            Rectangle x = new Rectangle((int)ship.Position.X - Globals.loader.ship.GetTexture(ship.Name).Width / 2, (int)ship.Position.Y - Globals.loader.ship.GetTexture(ship.Name).Height / 2, (int)Globals.loader.ship.GetTexture(ship.Name).Width * 2, (int)Globals.loader.ship.GetTexture(ship.Name).Height * 2);
                            spriteBatch.Draw(Globals.loader.shield, x, Color.White);
                        }
                    }
                    if (entity is PlayerShip)
                    {
                        if (Globals.loader.player.GetData().Shield > 0)
                        {
                            spriteBatch.Draw(Globals.loader.playerShield, new Vector2(entity.Position.X - 9, entity.Position.Y - 9), Color.White);
                        }
                    }
                    spriteBatch.End();
                }

                // If the game is transitioning on or off, fade it out to black.
                if (screen.TransitionPosition > 0 || screen.pauseAlpha > 0)
                {
                    float alpha = MathHelper.Lerp(1f - screen.TransitionAlpha, 1f, screen.pauseAlpha / 2);

                    spriteBatch.Begin();
                    spriteBatch.Draw(Globals.loader.blankTexture,
                     Constants.fullscreenRectangle,
                     Color.Black * alpha);
                    spriteBatch.End();
                }
            }
            base.Draw(gameTime);
        }
    }
}
