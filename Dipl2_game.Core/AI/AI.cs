using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace Dipl2
{
    public class AI : Microsoft.Xna.Framework.GameComponent
    {
        public AI(Game game)
            : base(game)
        {
        }

        public override void Initialize()
        {
            base.Initialize();
        }

        public override void Update(GameTime gameTime)
        {
            float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;
            foreach (Entity entity in Scene.listOfEntities)
            {
                if (entity is Ship)
                {
                    Ship ship = (Ship)entity;

                    // Does ship need to fire ?
                    ship.TimeSinceLastShot += elapsed;
                    if (ship.TimeSinceLastShot > Globals.loader.bullet.GetData(ship.Bullet).RateOfFire - (Globals.loader.bullet.GetData(ship.Bullet).RateOfFireGain * (float)ship.BulletLevel))
                    {
                        FireBullet(ship);
                        ship.TimeSinceLastShot = 0f;
                    }

                    // Ship movement AI
                    if (ship.Ai == "basic")
                    {
                        // do nothing
                    }
                    else if (ship.Ai == "zikzak")
                    {
                        ship.TimeSinceLastCourseChange += elapsed;
                        if (ship.TimeSinceLastCourseChange > 3.0f)
                        {
                            ship.Direction = new Vector2(ship.Direction.X, ship.Direction.Y * (-1));
                            ship.TimeSinceLastCourseChange = 0f;
                        }
                    }
                    else if (ship.Ai == "straightarrow")
                    {
                        ship.Direction = new Vector2(-1, 0);
                    }
                    else if (ship.Ai == "random")
                    {
                        ship.TimeSinceLastCourseChange += elapsed;
                        if (ship.TimeSinceLastCourseChange > 6.0f)
                        {
                            int rnd = Globals.random.Next(1, 100);
                            if (rnd < 50)
                                ship.Direction = new Vector2(ship.Direction.X, ship.Direction.Y * (-1));
                            else if (rnd < 80)
                                ship.Speed = ship.MaxSpeed;
                            else if (rnd < 90)
                                ship.Speed = ship.MaxSpeed * 1.3f;
                            else if (rnd < 100)
                                ship.Direction = new Vector2(-1, 0);
                            ship.TimeSinceLastCourseChange = Globals.random.Next(1, 5);
                        }
                    }
                    else if (ship.Ai == "boss")
                    {
                        ship.TimeSinceLastCourseChange += elapsed;

                        // Enter screen from right, then bounce horizontally on the right half of the screen
                        if (ship.Position.X < Constants.viewport.X / 2 && ship.Direction.X < 0)
                        {
                            ship.Direction = new Vector2(-ship.Direction.X, ship.Direction.Y);
                        }
                        else if (ship.Position.X > Constants.viewport.X - Globals.loader.ship.GetTexture(ship.Name).Width && ship.Direction.X > 0 && ship.TimeSinceLastCourseChange > 2f)
                        {
                            ship.Direction = new Vector2(-ship.Direction.X, ship.Direction.Y);
                        }

                        // Bounce vertically at top and bottom edges
                        if ((ship.Position.Y < 0 && ship.Direction.Y < 0) ||
                            (ship.Position.Y > Constants.viewport.Y - Globals.loader.ship.GetTexture(ship.Name).Height && ship.Direction.Y > 0))
                        {
                            ship.Direction = new Vector2(ship.Direction.X, -ship.Direction.Y);
                        }

                        if (ship.TimeSinceLastCourseChange > 5f)
                        {
                            float rnd = (float)Globals.random.Next(20, 100) / 100.0f;
                            int rnd2 = Globals.random.Next(1, 3);
                            if (rnd2 == 1)
                                ship.Direction = new Vector2(ship.Direction.X, rnd);
                            else
                                ship.Direction = new Vector2(ship.Direction.X, -rnd);
                            ship.TimeSinceLastCourseChange = 0f;
                        }
                    }
                }
                else if (entity is BulletHoming)
                {
                    BulletHoming bullet = (BulletHoming)entity;
                    bullet.TimeAlive += elapsed;
                    bullet.InitiateCourseCorrection();
                }
            }
            base.Update(gameTime);
        }

        private void FireBullet(Ship ship)
        {
            var shipTex = Globals.loader.ship.GetTexture(ship.Name);
            float spawnX = ship.Ai == "boss"
                ? Math.Min(ship.Position.X, Constants.viewport.X - 20f)
                : ship.Position.X + (shipTex.Width / 2f);
            float spawnY = ship.Position.Y + (shipTex.Height / 2f);
            Vector2 spawnPos = new Vector2(spawnX, spawnY);

            string bulletType = Globals.loader.bullet.GetData(ship.Bullet).Type;

            if (bulletType == "basic")
            {
                Bullet bullet = (Bullet)Globals.loader.bullet.GetData(ship.Bullet).Clone();
                bullet.Position = spawnPos;
                bullet.Direction = new Vector2(-1, 0);
                bullet.Level = ship.BulletLevel;
                FireBullet(bullet);
            }
            else if (bulletType == "homing")
            {
                BulletHoming bullet = new BulletHoming((Bullet)Globals.loader.bullet.GetData(ship.Bullet).Clone());
                bullet.Position = spawnPos;
                bullet.Target = Globals.loader.player.GetData();
                bullet.InitiateCourseCorrection();
                bullet.Level = ship.BulletLevel;
                FireBullet(bullet);
            }
            else if (bulletType == "direct")
            {
                Bullet bullet = (Bullet)Globals.loader.bullet.GetData(ship.Bullet).Clone();
                bullet.Position = spawnPos;
                Vector2 dir = Globals.loader.player.GetData().Position - bullet.Position;
                if (dir.LengthSquared() > 0.001f)
                    dir.Normalize();
                else
                    dir = new Vector2(-1, 0);
                bullet.Direction = dir;
                bullet.Level = ship.BulletLevel;
                FireBullet(bullet);
            }
        }

        private void FireBullet(Bullet bullet)
        {
            bullet.Speed = bullet.MaxSpeed;
            bullet.AiOwned = true;
            bullet.Fire();
        }
    }
}
