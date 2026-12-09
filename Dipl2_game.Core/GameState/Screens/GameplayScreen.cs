using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Input.Touch;

namespace Dipl2
{
    public class GameplayScreen : GameScreen
    {
        #region Fields

        public float pauseAlpha;
        private int activeTouchId = -1;
        private Vector2 touchAnchorVirtual;
        private Vector2 shipAnchorPos;

        #endregion

        #region Initialization

        public GameplayScreen()
        {
            TransitionOnTime = TimeSpan.FromSeconds(1.5);
            TransitionOffTime = TimeSpan.FromSeconds(0.5);
        }

        #endregion

        #region Update

        public override void Update(GameTime gameTime, bool otherScreenHasFocus,
                                                       bool coveredByOtherScreen)
        {
            base.Update(gameTime, otherScreenHasFocus, false);

            if (coveredByOtherScreen)
                pauseAlpha = Math.Min(pauseAlpha + 1f / 32, 1);
            else
                pauseAlpha = Math.Max(pauseAlpha - 1f / 32, 0);

            if (IsActive)
            {
                float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;
                Globals.loader.player.GetData().TimeSinceLastShot += elapsed;
            }
        }

        public override void HandleInput(InputState input)
        {
            if (input == null)
                throw new ArgumentNullException("input");

            int playerIndex = (int)(ControllingPlayer ?? PlayerIndex.One);

            KeyboardState keyboardState = input.CurrentKeyboardStates[playerIndex];
            GamePadState gamePadState = input.CurrentGamePadStates[playerIndex];

            bool gamePadDisconnected = !gamePadState.IsConnected &&
                                       input.GamePadWasConnected[playerIndex];

            if (input.IsPauseGame(ControllingPlayer) || gamePadDisconnected)
            {
                ScreenManager.AddScreen(new PauseMenuScreen(), ControllingPlayer);
                Globals.OnGameStateChanged("paused");
            }
            else
            {
                Globals.gameIsPaused = false;
                var playerData = Globals.loader.player.GetData();
                var playerTex = Globals.loader.player.GetTexture();

                if (keyboardState.IsKeyDown(Keys.W) || keyboardState.IsKeyDown(Keys.Up))
                {
                    if (playerData.Position.Y > 0)
                        playerData.Position = new Vector2(playerData.Position.X, playerData.Position.Y - 3);
                }
                else if (keyboardState.IsKeyDown(Keys.S) || keyboardState.IsKeyDown(Keys.Down))
                {
                    if (playerData.Position.Y < (Constants.viewport.Y - playerTex.Height))
                        playerData.Position = new Vector2(playerData.Position.X, playerData.Position.Y + 3);
                }

                if (keyboardState.IsKeyDown(Keys.A) || keyboardState.IsKeyDown(Keys.Left))
                {
                    if (playerData.Position.X > 0)
                        playerData.Position = new Vector2(playerData.Position.X - 3, playerData.Position.Y);
                    if (playerData.ExhaustType != 2)
                        playerData.ExhaustType = 2;
                }
                else if (keyboardState.IsKeyDown(Keys.D) || keyboardState.IsKeyDown(Keys.Right))
                {
                    if (playerData.Position.X < (Constants.viewport.X - playerTex.Width))
                        playerData.Position = new Vector2(playerData.Position.X + 3, playerData.Position.Y);
                    if (playerData.ExhaustType != 1)
                        playerData.ExhaustType = 1;
                }
                else
                {
                    if (playerData.ExhaustType != 0)
                        playerData.ExhaustType = 0;
                }

                bool shootRequested = keyboardState.IsKeyDown(Keys.Space);

                if (input.CurrentTouchState.Count > 0)
                {
                    TouchLocation activeTouch = input.CurrentTouchState[0];
                    bool foundExisting = false;

                    if (activeTouchId != -1)
                    {
                        foreach (TouchLocation t in input.CurrentTouchState)
                        {
                            if (t.Id == activeTouchId && t.State != TouchLocationState.Released && t.State != TouchLocationState.Invalid)
                            {
                                activeTouch = t;
                                foundExisting = true;
                                break;
                            }
                        }
                    }

                    Vector2 currentVirtual = Renderer.ScreenToVirtual(activeTouch.Position);

                    if (!foundExisting || activeTouch.State == TouchLocationState.Pressed)
                    {
                        activeTouchId = activeTouch.Id;
                        touchAnchorVirtual = currentVirtual;
                        shipAnchorPos = playerData.Position;
                    }
                    else
                    {
                        Vector2 fingerDelta = currentVirtual - touchAnchorVirtual;
                        Vector2 newPos = new Vector2(
                            MathHelper.Clamp(shipAnchorPos.X + fingerDelta.X, 0, Constants.viewport.X - playerTex.Width),
                            MathHelper.Clamp(shipAnchorPos.Y + fingerDelta.Y, 0, Constants.viewport.Y - playerTex.Height)
                        );

                        float moveX = newPos.X - playerData.Position.X;
                        if (moveX < -0.5f) playerData.ExhaustType = 2;
                        else if (moveX > 0.5f) playerData.ExhaustType = 1;
                        else playerData.ExhaustType = 0;

                        playerData.Position = newPos;
                    }

                    shootRequested = true;
                }
                else
                {
                    activeTouchId = -1;
                }

                if (shootRequested)
                {
                    if (playerData.TimeSinceLastShot > (Globals.loader.bullet.GetData(playerData.Bullet).RateOfFire - (Globals.loader.bullet.GetData(playerData.Bullet).RateOfFireGain * (float)playerData.BulletLevel)))
                    {
                        Bullet bullet = (Bullet)Globals.loader.bullet.GetData(playerData.Bullet).Clone();
                        bullet.Position = new Vector2(
                            playerData.Position.X + (playerTex.Width / 2),
                            playerData.Position.Y + (playerTex.Height / 2)
                        );
                        bullet.Speed = bullet.MaxSpeed;
                        bullet.Direction = new Vector2(1, 0);
                        bullet.AiOwned = false;
                        bullet.Level = Globals.loader.player.GetData().BulletLevel;
                        bullet.Fire();
                        playerData.TimeSinceLastShot = 0f;
                    }
                }
            }
        }

        #endregion
    }
}
