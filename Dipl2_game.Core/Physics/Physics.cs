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
    public class Physics : Microsoft.Xna.Framework.GameComponent
    {
        public Physics(Game game)
            : base(game)
        {

        }


        public override void Initialize()
        {

            base.Initialize();
        }


        public override void Update(GameTime gameTime)
        {
            foreach (Entity entity in Scene.listOfEntities)
            {

                // Entity collision
                foreach (Entity entity2 in Scene.listOfEntities)
                {
                    if( entity != entity2 &&
                        RectangleCollision.Check(Globals.loader.GetTexture(entity),entity.Position,Globals.loader.GetTexture(entity2),entity2.Position) )
                    {
                        // raise collision event
                        entity.OnCollision(entity2);
                    }
                }

                // Entity movement 
                entity.Position += entity.Direction * (float)gameTime.ElapsedGameTime.TotalSeconds * entity.Speed;
            }

            base.Update(gameTime);
        }
    }
}
