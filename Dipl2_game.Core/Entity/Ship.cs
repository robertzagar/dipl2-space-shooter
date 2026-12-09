using System;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace Dipl2
{
    public class Ship : Entity
    {
        public String Type { get; set; }

        public float MaxSpeed { get; set; }

        public int Hull { get; set; }
        public int Armor { get; set; }
        public int Shield { get; set; }

        public String Ai { get; set; }

        public String Bullet { get; set; }
        public int BulletLevel { get; set; }

        public String ExhaustAnimation { get; set; }
        public String ExplosionAnimation { get; set; }

        public bool IsAnimated { get; set; }
        public String Animation { get; set; }

        public float TimeSinceLastShot { get; set; }
        public float TimeSinceLastCourseChange { get; set; }

        public override void HandleCollision(object sender, CollisionEventArgs eventArgs)
        {
            // with another ship
            if (eventArgs.with is Ship)
                this.Direction = new Vector2(this.Direction.X, this.Direction.Y * (-1));

            // with player's ship
            else if (eventArgs.with is PlayerShip)
                Explode();

            // with player's bullet
            else if (eventArgs.with is Bullet)
            {
                Bullet bullet = (Bullet)eventArgs.with;
                if (!bullet.AiOwned)
                    ApplyDamage((bullet.Damage * 2) + (bullet.DamageGain * bullet.Level));
            }
        }

        // Applies damage to self
        public void ApplyDamage(int damage)
        {
            if (Shield > 0 && damage <= Shield)
            {
                Shield -= damage;
                damage = 0;
            }
            else if(Shield > 0 && damage > Shield)
            {
                damage -= Shield;
                Shield = 0;
            }

            if(damage > 0)
            {
                if (Armor > 0 && damage <= Armor)
                {
                    Armor -= damage;
                    damage = 0;
                }
                else if(Armor > 0 && damage > Armor)
                {
                    damage -= Armor;
                    Armor = 0;
                }
            }

            if (damage > 0)
            {
                if (damage < Hull)
                {
                    Hull -= damage;
                    damage = 0;
                }
                else if (damage >= Hull)
                    Explode();
            }
        }

        // Explode self
        private void Explode()
        {
            DropPowerUp();
            this.Speed = 0;
            Scene.removeList.Add(this);
            AnimationSystem.OnNewAnimation(this.ExplosionAnimation, false, this);
            Sound.OnNewSound("explosion");
            Globals.currentScore += 100 * (int)( Math.Pow((float)Globals.currentLevel, (1.0f / 3.0f)) );
        }

        private void DropPowerUp()
        {
            int chance = Globals.random.Next(0, 100);
            String type = "none";
            PowerUp powerUp = new PowerUp();
            List<PowerUp> powerUpList = Globals.loader.powerUp.GetData();
            int i = 0;
            int combinedChance = 0;
            while (type == "none" && i < powerUpList.Count)
            {
                powerUp = powerUpList[i];
                combinedChance += powerUp.Chance;
                if (chance < combinedChance)
                    type = powerUp.Name;
                i++;
            }

            if (type != "none")
            {
                powerUp = (PowerUp)powerUp.Clone();
                powerUp.Place(this.Position);
            }
        }

        public void LaunchShip()
        {
            if(this.Type != "boss")
                AnimationSystem.OnNewAnimation(this.ExhaustAnimation, true, this);
            this.TimeSinceLastCourseChange = 0f;
            this.TimeSinceLastShot = 0f;
            Scene.addList.Add(this);
        }
    }
}
