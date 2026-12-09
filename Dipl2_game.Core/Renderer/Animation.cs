using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Dipl2
{
    public class Animation : ICloneable
    {
        public String name;
        public int frameCount;
        public float timePerFrame;
        public Boolean loops;
        public int currentFrame = 0;
        public float totalElapsedTime = 0f;
        public Vector2 position = Vector2.Zero;
        public Entity attached = null;

        public void Update(GameTime gameTime)
        {
            totalElapsedTime += (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (totalElapsedTime > timePerFrame)
            {
                currentFrame++;
                // Keep the Frame between 0 and the total frames, minus one.
                currentFrame = currentFrame % frameCount;
                if (currentFrame == 0 && loops == false)
                    AnimationSystem.finishedAnimations.Add(this);
                totalElapsedTime -= timePerFrame;
            }
            if (attached != null)
            {
                position = attached.Position;
                if (attached is Ship)
                {
                    if(this.name == "bomberExhaust")
                        position.X += 40;
                    else
                        position.X += 24;
                }
                else if (attached is PlayerShip)
                {
                    position.Y -= 8;
                    if (Globals.loader.player.GetData().ExhaustType == 0)
                        position.X -= 32;
                    else if (Globals.loader.player.GetData().ExhaustType == 1)
                        position.X -= 42;
                    else if (Globals.loader.player.GetData().ExhaustType == 2)
                        position.X -= 22;
                }
            }
            if (attached != null && attached.Speed == 0)
                AnimationSystem.finishedAnimations.Add(this);
        }

        public void Draw(SpriteBatch batch)
        {
            int FrameWidth = Globals.loader.animation.GetTexture(this.name).Width / this.frameCount;
            Rectangle sourcerect = new Rectangle(FrameWidth * this.currentFrame, 0,
                                                    FrameWidth, Globals.loader.animation.GetTexture(this.name).Height);
            batch.Begin();
            batch.Draw(Globals.loader.animation.GetTexture(this.name), this.position, sourcerect, Color.White);
            batch.End();
        }

        public object Clone()
        {
            return MemberwiseClone();
        }
    }
}
