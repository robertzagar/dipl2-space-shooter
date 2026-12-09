using System;
using Microsoft.Xna.Framework;

namespace Dipl2
{
    public class PowerUp:Entity
    {
        public int Chance { get; set; }

        public int Hull { get; set; }
        public int Armor { get; set; }
        public int Shield { get; set; }

        public int Money { get; set; }

        public int DamageToAI { get; set; }
        public int DamageToPlayer { get; set; }

        public int WeaponLevel { get; set; }

        public String Bullet { get; set; }
        public string PickUpSound { get; set; }
        public string OnUseAnimation { get; set; }

        public Boolean IsAnimated { get; set; }
        public String Animation { get; set; }

        public override void HandleCollision(object sender, CollisionEventArgs eventArgs)
        {

            // with player's ship
            if (eventArgs.with is PlayerShip)
            {
                Sound.OnNewSound(this.PickUpSound);
                AnimationSystem.OnNewAnimation(this.OnUseAnimation, false, this);
                Globals.loader.player.GetData().Hull += this.Hull;
                if (Globals.loader.player.GetData().Hull > Globals.loader.player.GetData().MaxHull)
                    Globals.loader.player.GetData().Hull = Globals.loader.player.GetData().MaxHull;
                Globals.loader.player.GetData().Armor += this.Armor;
                if (Globals.loader.player.GetData().Armor > Globals.loader.player.GetData().MaxArmor)
                    Globals.loader.player.GetData().Armor = Globals.loader.player.GetData().MaxArmor;
                Globals.loader.player.GetData().Shield += this.Shield;
                if (Globals.loader.player.GetData().Shield > Globals.loader.player.GetData().MaxShield)
                    Globals.loader.player.GetData().Shield = Globals.loader.player.GetData().MaxShield;
                Globals.currentScore += this.Money;
                GUIScreen.OnHealthChange(Globals.loader.player.GetData());

                if (DamageToAI != 0)
                {
                    foreach(Entity entity in Scene.listOfEntities)
                    {
                        if (entity is Ship)
                        {
                            Ship ship = (Ship)entity;
                            ship.ApplyDamage(DamageToAI);
                        }
                    }
                }
                if (DamageToPlayer != 0)
                    Globals.loader.player.GetData().ApplyDamage(DamageToPlayer);

                if (WeaponLevel != 0 && Globals.loader.player.GetData().BulletLevel < 11)
                {
                    Globals.loader.player.GetData().BulletLevel += WeaponLevel;
                    GUIScreen.OnWeaponChange("null");
                }

                if (Bullet != "null" && Bullet != Globals.loader.player.GetData().Bullet)
                {
                    Globals.loader.player.GetData().Bullet = this.Bullet;
                    Globals.loader.player.GetData().BulletLevel = 1;
                    GUIScreen.OnWeaponChange(this.Name);
                }
                else if (Bullet != "null" && Bullet == Globals.loader.player.GetData().Bullet && Globals.loader.player.GetData().BulletLevel < 11)
                {
                    Globals.loader.player.GetData().BulletLevel++;
                    GUIScreen.OnWeaponChange(this.Name);
                }

                Scene.removeList.Add(this);
            }

            // with player's bullet
            else if (eventArgs.with is Bullet)
            {
                Bullet bullet = (Bullet)eventArgs.with;
                if (!bullet.AiOwned)
                {
                    //explode?
                }
            }
        }

        public void Place(Vector2 position)
        {
            this.Position = position;
            this.Speed = 80;
            this.Direction = new Vector2(-1, 0);
            Scene.addList.Add(this);
        }
    }
}
