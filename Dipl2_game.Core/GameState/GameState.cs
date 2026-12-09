using System;
using System.Diagnostics;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace Dipl2
{

    public class GameState : GameComponent
    {
        #region Fields

        List<GameScreen> screensToUpdate = new List<GameScreen>();

        InputState input = new InputState();

        //bool isInitialized;

        bool traceEnabled;

        #endregion

        #region Properties

        public bool TraceEnabled
        {
            get { return traceEnabled; }
            set { traceEnabled = value; }
        }


        #endregion

        #region Initialization


        public GameState(Game game)
            : base(game)
        {


        }


        public override void Initialize()
        {
            base.Initialize();

            //isInitialized = true;
        }

        #endregion

        #region Update


        public override void Update(GameTime gameTime)
        {
            // Read the keyboard and gamepad.
            input.Update();

            // Make a copy of the master screen list, to avoid confusion if
            // the process of updating one screen adds or removes others.
            screensToUpdate.Clear();

            foreach (GameScreen screen in Scene.screens)
                screensToUpdate.Add(screen);

            bool otherScreenHasFocus = !Game.IsActive;
            bool coveredByOtherScreen = false;

            // Loop as long as there are screens waiting to be updated.
            while (screensToUpdate.Count > 0)
            {
                // Pop the topmost screen off the waiting list.
                GameScreen screen = screensToUpdate[screensToUpdate.Count - 1];

                screensToUpdate.RemoveAt(screensToUpdate.Count - 1);

                // Update the screen.
                if (screen is LoaderScreen)
                {
                    Game.IsFixedTimeStep = false;
                    LoaderScreen loaderScreen = (LoaderScreen)screen;
                    Globals.loader = loaderScreen.Update(gameTime, otherScreenHasFocus, coveredByOtherScreen);

                    if (Globals.loader != null)
                    {
                        Game.IsFixedTimeStep = true;
                        loaderScreen.ExitScreen();
                        GameScreen[] screensToLoad = new GameScreen[2];
                        screensToLoad[0] = new BackgroundScreen();
                        screensToLoad[1] = new MainMenuScreen();
                        LoadingScreen.Load(screen.ScreenManager, true, null,
                               screensToLoad);
                    }
                }
                else
                    screen.Update(gameTime, otherScreenHasFocus, coveredByOtherScreen);

                if (screen.ScreenState == ScreenState.TransitionOn ||
                    screen.ScreenState == ScreenState.Active)
                {
                    // If this is the first active screen we came across,
                    // give it a chance to handle input.
                    if (!otherScreenHasFocus)
                    {
                        screen.HandleInput(input);

                        otherScreenHasFocus = true;
                    }



                    // If this is an active non-popup, inform any subsequent
                    // screens that they are covered by it.
                    if (!screen.IsPopup)
                        coveredByOtherScreen = true;
                }
            }

            // Print debug trace?
            if (traceEnabled)
                TraceScreens();
        }


        void TraceScreens()
        {
            List<string> screenNames = new List<string>();

            foreach (GameScreen screen in Scene.screens)
                screenNames.Add(screen.GetType().Name);

            Debug.WriteLine(string.Join(", ", screenNames.ToArray()));
        }

        #endregion

        #region Public Methods


        public void AddScreen(GameScreen screen, PlayerIndex? controllingPlayer)
        {
            screen.ControllingPlayer = controllingPlayer;
            screen.ScreenManager = this;
            screen.IsExiting = false;

            Scene.screens.Add(screen);
            ScreenRenderer.OnScreensChanged("add", screen);
        }


        public void RemoveScreen(GameScreen screen)
        {
            Scene.screens.Remove(screen);
            screensToUpdate.Remove(screen);
            ScreenRenderer.OnScreensChanged("remove", screen);
        }


        public GameScreen[] GetScreens()
        {
            return Scene.screens.ToArray();
        }

        #endregion
    }
}
