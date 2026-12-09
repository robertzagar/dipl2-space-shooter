using System;

namespace Dipl2
{
    public class CollisionEventArgs:EventArgs
    {
        public Entity with;

        public CollisionEventArgs(Entity newWith)
        {
            with = newWith;
        }
    }
}
