using System;

namespace Dipl2
{
    public class Bullet : Entity
    {
        public String Type { get; set; }

        public float MaxSpeed { get; set; }
        public float RateOfFire { get; set; }
        public int Damage { get; set; }

        public int Level { get; set; }
        public float RateOfFireGain { get; set; }
        public int DamageGain { get; set; }

        public bool IsAnimated { get; set; }
        public String Animation { get; set; }

        public String FireSound { get; set; }
        public String HitSound { get; set; }
        public String FireAnimation { get; set; }
        public String HitAnimation { get; set; }

        public Boolean AiOwned;

        public override void HandleCollision(object sender, CollisionEventArgs eventArgs)
        {
            // with ai ship
            if (eventArgs.with is Ship && !this.AiOwned)
                Explode();
            // with player's ship
            else if (eventArgs.with is PlayerShip && this.AiOwned)
                Explode();
            // with opposing bullet
            else if (eventArgs.with is Bullet otherBullet && otherBullet.AiOwned != this.AiOwned)
                Explode();
        }

        protected void Explode()
        {
            Scene.removeList.Add(this);
            AnimationSystem.OnNewAnimation(this.HitAnimation, false, this);
            Sound.OnNewSound(this.HitSound);
        }

        public void Fire()
        {
            Scene.addList.Add(this);
            Sound.OnNewSound(this.FireSound);
            AnimationSystem.OnNewAnimation(this.FireAnimation, false, this);
        }
    }
}
