using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Media;

namespace Dipl2
{

    // Loader is responsible for incrementally loading the content.
    public class Loader : IEnumerable<float> {

        // Everything to be loaded is a member:
        public BulletLoader bullet;
        public ShipLoader ship;
        public AnimationLoader animation;
        public SoundLoader sound;
        public MusicLoader music;
        public LevelLoader level;
        public PlayerShipLoader player;
        public PowerUpLoader powerUp;
        public Texture2D naslovnaOzadje1;
        public Texture2D messageBoxGradient;
        public Texture2D blankTexture;
        public Texture2D bar;
        public Texture2D shield;
        public Texture2D playerShield;
        public Texture2D labelBackground;
        public SpriteFont[] font;
        public Texture2D nebula;
        public Texture2D distantStars;
        public Texture2D closeStars;
        public Texture2D weaponStatusDisplayBackground;


        ContentManager Content;
        int loadedItems = 0;
        int totalItems;

        public Loader() {
            this.Content = Renderer.content;
        }

        IEnumerator IEnumerable.GetEnumerator() {
            return GetEnumerator();
        }

        public IEnumerator<float> GetEnumerator() {
            // This function loads all the items, yielding the progress after each one.

            // we have to load any lists of items first, so we know how many steps will be in the loading bar

            // How many items will we load
            totalItems = 1 + // init
                         1 + // bullets
                         1 + // ships
                         1 + // animations
                         1 + // powerups
                         1 + // player ship
                         1 + // sound effects
                         1 + // music
                         1 + // title background
                         1 + // message box gradient
                         1 + //blank texture
                         4 + // fonts
                         1; // levels
                            
            // init
            yield return progress();


            bullet = new BulletLoader();
            yield return progress();

            ship = new ShipLoader();
            yield return progress();

            animation = new AnimationLoader();
            yield return progress();

            sound = new SoundLoader();
            yield return progress();

            music = new MusicLoader();
            yield return progress();

            level = new LevelLoader();
            yield return progress();

            player = new PlayerShipLoader();
            yield return progress();

            powerUp = new PowerUpLoader();
            yield return progress();




            #region Naslovna - ozadje
            naslovnaOzadje1 = Content.Load<Texture2D>("Teksture/Menu/naslovna");
            yield return progress();
            #endregion

            #region message box gradient
            messageBoxGradient = Content.Load<Texture2D>("Teksture/Menu/gradient");
            yield return progress();
            #endregion

            #region  blank texture
            blankTexture = Content.Load<Texture2D>("Teksture/Menu/blank");
            yield return progress();
            #endregion

            bar = Content.Load<Texture2D>("Teksture/GUI/bar");
            shield = Content.Load<Texture2D>("Teksture/shield2");
            playerShield = Content.Load<Texture2D>("Teksture/playerShield");
            labelBackground = Content.Load<Texture2D>("Teksture/score_background");

            nebula = Content.Load<Texture2D>("Teksture/Parallax/nebula");
            distantStars = Content.Load<Texture2D>("Teksture/Parallax/distantStars");
            closeStars = Content.Load<Texture2D>("Teksture/Parallax/closeStars");

            weaponStatusDisplayBackground = Content.Load<Texture2D>("Teksture/GUI/guipart");

            #region Pisave
            font = new SpriteFont[4];

            font[0] = Content.Load<SpriteFont>(@"Pisave/font");
            yield return progress();
            font[1] = Content.Load<SpriteFont>(@"Pisave/CalendarNote");
            yield return progress();
            font[2] = Content.Load<SpriteFont>(@"Pisave/Optimus");
            yield return progress();
            font[3] = Content.Load<SpriteFont>(@"Pisave/roddenberry");
            yield return progress();
            #endregion

            string loadedCheckMessage = String.Format("Loaded {0} items. Expected {1} items.", loadedItems, totalItems);
            Debug.WriteLine(loadedCheckMessage);
            Debug.Assert(loadedItems == totalItems, "Loader.totalItems needs adjusting.", loadedCheckMessage);
            yield return 1;
        }

        float progress() {
            ++loadedItems;
            return (float)loadedItems / totalItems;
        }


        public Texture2D GetTexture(String name)
        {
            if (name == "nebula")
                return this.nebula;
            else if (name == "distantStars")
                return this.distantStars;
            else if (name == "closeStars")
                return this.closeStars;
            else
                return null;
        }

        public Texture2D GetTexture(Entity entity)
        {
            if (entity is Ship)
                return ship.GetTexture(entity.Name);
            else if (entity is Bullet)
                return bullet.GetTexture(entity.Name);
            else if (entity is PowerUp)
                return powerUp.GetTexture(entity.Name);
            else 
                return player.GetTexture();
        }
    }
}
