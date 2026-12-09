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
    public class Gameplay : Microsoft.Xna.Framework.GameComponent
    {
        GameState gameState;
        LevelGenerator levelGenerator;
        Physics physics;
        AI ai;
        SoundSystem soundSystem;
        public static Loader loader;

        public Gameplay(Game game)
            : base(game)
        {
            // Gamestate manager
            gameState = new GameState(game);
            Game.Components.Add(gameState);

            // Level generator
            levelGenerator = new LevelGenerator(game);
            Game.Components.Add(levelGenerator);
            levelGenerator.Enabled = false;

            // physics
            physics = new Physics(game);
            Game.Components.Add(physics);
            physics.Enabled = false;

            // ai
            ai = new AI(game);
            Game.Components.Add(ai);
            ai.Enabled = false;

            // sound
            soundSystem = new SoundSystem(game);
            Game.Components.Add(soundSystem);

            //Renderer
            Game.Components.Add(new Renderer(game));

            gameState.AddScreen(new LoaderScreen(), null);
        }

        public override void Initialize()
        {
            Globals.GameStateChanged += SwitchActiveComponents;
            base.Initialize();
        }

        public void SwitchActiveComponents(object sender, GlobalEventArgs eventArgs)
        {
            if(eventArgs.status == "stopped")
            {
                Globals.gameIsRunning = false;
                levelGenerator.Enabled = false;
                physics.Enabled = false;
                ai.Enabled = false;
                levelGenerator.Reset();
            }
            else if(eventArgs.status == "paused")
            {
                Globals.gameIsPaused = true;
                levelGenerator.Enabled = false;
                physics.Enabled = false;
                ai.Enabled = false;
            }
            else if (eventArgs.status == "running")
            {
                Globals.gameIsRunning = true;
                Globals.gameIsPaused = false;
                levelGenerator.Enabled = true;
                physics.Enabled = true;
                ai.Enabled = true;
            }
        }


        public override void Update(GameTime gameTime)
        {
            if (Globals.gameIsRunning && !Globals.gameIsPaused)
            {
                // applies all changes to the scene made in previous cycle
                Scene.ApplyChanges();
                // prepares scene for changes in this cycle
                Scene.PrepareForChanges();
                // Applies game rules to the scene
                ApplyGameRules(gameTime);
            }

            base.Update(gameTime);
        }

        public void ApplyGameRules(GameTime gameTime)
        {
            // 1 - anything off screen gets removed
            foreach(Entity entity in Scene.listOfEntities)
            {
                Rectangle a = new Rectangle((int)entity.Position.X, (int)entity.Position.Y, Globals.loader.GetTexture(entity).Width, Globals.loader.GetTexture(entity).Height);
                if (!RectangleCollision.Check(a, Constants.onScreenRectangle))
                    Scene.removeList.Add(entity);
            }

            // 2 - if player dies it's game over
            if (Globals.gameIsEnding)
            {
                if (Globals.timeToGameOver > 3.0f)
                {
                    GameScreen[] screensToLoad = new GameScreen[2];
                    screensToLoad[0] = new BackgroundScreen();
                    screensToLoad[1] = new InputBoxScreen();
                    LoadingScreen.Load(Scene.screens.First().ScreenManager, true, null,
                           screensToLoad);
                    Globals.OnGameStateChanged("stopped");
                }
                else
                {
                    float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;
                    Globals.timeToGameOver += elapsed;
                }
            }

            //3 - player shield regenerates
            Globals.loader.player.GetData().ShieldRegen(gameTime);
        }
    }
}
