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

    public delegate void NewAnimationEventHandler(object sender, NewAnimationEventArgs e);

    public class AnimationSystem : Microsoft.Xna.Framework.DrawableGameComponent
    {
        SpriteBatch batch;
        List<Animation> activeAnimations;
        public static List<Animation> finishedAnimations;
        List<Animation> startingAnimations;
        public static event NewAnimationEventHandler NewAnimation;

        public AnimationSystem(Game game)
            : base(game)
        {
            
        }

        public static void OnNewAnimation(String name, Boolean attached, Entity sender)
        {
            if (NewAnimation != null)
            {
                NewAnimation(null, new NewAnimationEventArgs(name, attached, sender));
            }
        }

        public void newAnimation(object sender, NewAnimationEventArgs eventArgs)
        {
            Animation anim = (Animation)Globals.loader.animation.GetData(eventArgs.name).Clone();
            anim.position = eventArgs.sender.Position;
            if (eventArgs.attached)
                anim.attached = eventArgs.sender;
            startingAnimations.Add(anim);
        }


        public override void Initialize()
        {
            NewAnimation += newAnimation;
            activeAnimations = new List<Animation>();
            startingAnimations = new List<Animation>();
            finishedAnimations = new List<Animation>();
            base.Initialize();
        }

        protected override void LoadContent()
        {
            batch = new SpriteBatch(GraphicsDevice);
        }


        public override void Update(GameTime gameTime)
        {
            foreach (Animation animation in activeAnimations)
                animation.Update(gameTime);
            foreach (Animation animation in finishedAnimations)
                activeAnimations.Remove(animation);
            finishedAnimations = new List<Animation>();
            foreach (Animation animation in startingAnimations)
                activeAnimations.Add(animation);
            startingAnimations = new List<Animation>();
            base.Update(gameTime);
        }

        public override void Draw(GameTime gameTime)
        {
            foreach (Animation animation in activeAnimations)
                animation.Draw(batch);
            base.Draw(gameTime);
        }

        public void Clean()
        {
            activeAnimations = new List<Animation>();
            finishedAnimations = new List<Animation>();
            startingAnimations = new List<Animation>();
        }
    }
}
