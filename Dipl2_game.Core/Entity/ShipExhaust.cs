//using System;

//namespace Dipl2
//{
//    public class ShipExhaust:Animation
//    {
//        public Entity attached;

//        public ShipExhaust(Entity entity)
//        {
//            Ship ship = (Ship) entity;
//            Animation anim = (Animation)Globals.loader.animation.GetData(ship.exhaustAnimation).Clone();
//            this.frameCount = anim.frameCount;
//            this.timePerFrame = anim.timePerFrame;
//            this.name = anim.name;
//            attached = entity;
//        }

//        public void UpdatePosition()
//        {
//            if (attached != null)
//                this.position = attached.position;
//            else
//                Scene.removeList.Add(this);
//            this.position.X += 16;
//        }

//        public void UpdateFrame(float elapsed)
//        {
//            if (!alive)
//                return;
//            totalElapsedTime += elapsed;
//            if (totalElapsedTime > timePerFrame)
//            {
//                currentFrame++;
//                // Keep the Frame between 0 and the total frames, minus one.
//                currentFrame = currentFrame % frameCount;
//                totalElapsedTime -= timePerFrame;
//            }
//        }
//    }
//}
