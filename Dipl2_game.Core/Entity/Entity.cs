using System;
using Microsoft.Xna.Framework;

namespace Dipl2
{
    public delegate void CollisionEventHandler(object sender, CollisionEventArgs e);

    public class Entity:ICloneable
    {
        public String Name { get; set; }
        public Vector2 Position { get; set; }
        public Vector2 Direction { get; set; }
        public float Speed { get; set; }

        public event CollisionEventHandler Collision;

        public void OnCollision(Entity with)
        {
            if (Collision != null)
            {
                Collision(this, new CollisionEventArgs(with));
            }
        }

        public object Clone() 
        {
            return MemberwiseClone();
        }

        public virtual void HandleCollision(object sender, CollisionEventArgs eventArgs) { }
    }
}
