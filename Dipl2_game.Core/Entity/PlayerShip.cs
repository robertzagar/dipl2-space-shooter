using System;
using Microsoft.Xna.Framework;

namespace Dipl2
{
    public class PlayerShip : Entity
    {
        public float MaxSpeed { get; set; }

        public int Hull { get; set; }
        public int Armor { get; set; }
        public int Shield { get; set; }

        public int MaxHull { get; set; }
        public int MaxArmor { get; set; }
        public int MaxShield { get; set; }

        public String Bullet { get; set; }
        public int BulletLevel { get; set; }

        public String ExhaustAnimation { get; set; }
        public byte ExhaustType { get; set; }

        public bool IsAnimated { get; set; }
        public String Animation { get; set; }

        public float TimeSinceLastShot { get; set; }
        private float timeSinceLastShieldRegen;
        private float timeSinceShieldWentOffline;

        public void Init()
        {
            this.Speed = 1;
            this.Hull = MaxHull;
            this.Armor = MaxArmor;
            this.Shield = MaxShield;
            this.Position = new Vector2(10, Constants.viewport.Y / 2);
            AnimationSystem.OnNewAnimation(this.ExhaustAnimation, true, this);
            this.BulletLevel = 10;
            this.Bullet = "smallGauss";
            this.ExhaustType = 0;
            TimeSinceLastShot = 0f;
            timeSinceLastShieldRegen = 0f;
            timeSinceShieldWentOffline = 0f;
            Scene.AddEntity(this);
        }

        public override void HandleCollision(object sender, CollisionEventArgs eventArgs)
        {
            // with ai ship
            if (eventArgs.with is Ship)
            {
                Ship ship = (Ship)eventArgs.with;
                ApplyDamage(ship.Shield + ship.Armor + ship.Hull);
            }
            // with enemy bullet
            else if (eventArgs.with is Bullet)
            {
                Bullet bullet = (Bullet)eventArgs.with;
                if (bullet.AiOwned)
                    ApplyDamage(bullet.Damage + (bullet.DamageGain * bullet.Level));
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
            else if (Shield > 0 && damage > Shield)
            {
                damage -= Shield;
                Shield = 0;
            }

            if (damage > 0)
            {
                if (Armor > 0 && damage <= Armor)
                {
                    Armor -= damage;
                    damage = 0;
                }
                else if (Armor > 0 && damage > Armor)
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
                {
                    Hull = 0;
                    Explode();
                }
            }
            GUIScreen.OnHealthChange(this);
        }

        // Explode self
        private void Explode()
        {
            this.Speed = 0;
            Scene.removeList.Add(this);
            AnimationSystem.OnNewAnimation("fighterExplosion", false, this);
            Sound.OnNewSound("explosion");
            Globals.gameIsEnding = true;
            GUIScreen.OnMessage("Game Over");
        }

        public void ShieldRegen(GameTime gameTime)
        {
            float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;;
            if(this.Shield == 0 && timeSinceShieldWentOffline == 0f)
                timeSinceShieldWentOffline += elapsed;
            if (timeSinceShieldWentOffline != 0f)
            {
                timeSinceShieldWentOffline += elapsed;
                if (timeSinceShieldWentOffline > 3.0f)
                {
                    Shield += (int)((float)MaxShield / 10.0f);
                    GUIScreen.OnHealthChange(this);
                    timeSinceShieldWentOffline = 0f;
                }
            }
            else
            {
                timeSinceLastShieldRegen += elapsed;
                if (timeSinceLastShieldRegen > 0.1f)
                {
                    if (this.Shield < this.MaxShield)
                    {
                        this.Shield += (int)((float)MaxShield / 100.0f);
                        GUIScreen.OnHealthChange(this);
                    }
                    timeSinceLastShieldRegen = 0f;
                }
            }
        }
    }
}
