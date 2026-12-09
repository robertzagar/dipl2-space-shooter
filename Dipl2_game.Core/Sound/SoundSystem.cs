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
    public class SoundSystem : Microsoft.Xna.Framework.GameComponent
    {
        Sound sound;
        Music music;

        public SoundSystem(Game game)
            : base(game)
        {
        }

        public override void Initialize()
        {
            sound = new Sound();
            music = new Music();
            base.Initialize();
        }

        public override void Update(GameTime gameTime)
        {
            sound.Update();
            music.Update();
            base.Update(gameTime);
        }

    }
}
