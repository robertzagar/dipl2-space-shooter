using System;
using Microsoft.Xna.Framework;

namespace Dipl2
{
    public class BulletHoming : Bullet
    {
        public Entity Target { get; set; }
        public float TimeAlive { get; set; }

        public BulletHoming(Bullet b)
        {
            this.Name = b.Name;
            this.Type = b.Type;
            this.MaxSpeed = b.MaxSpeed;
            this.Speed = b.Speed;
            this.RateOfFire = b.RateOfFire;
            this.Damage = b.Damage;
            this.IsAnimated = b.IsAnimated;
            this.Animation = b.Animation;
            this.FireSound = b.FireSound;
            this.HitSound = b.HitSound;
            this.FireAnimation = b.FireAnimation;
            this.HitAnimation = b.HitAnimation;
            this.AiOwned = b.AiOwned;
            this.TimeAlive = 0f;
        }

        public void InitiateCourseCorrection()
        {
            this.Direction = GetDirection(this.Position, Target.Position);
            if (this.TimeAlive > Globals.random.Next(4, 8))
                this.Explode();
        }

        // input position and target position
        // output normalized direction vector
        private Vector2 GetDirection(Vector2 origin, Vector2 target)
        {
            Vector2 result;
            result = target - origin;
            result.Normalize();
            return result;
        }
    }
}