using Microsoft.Xna.Framework;
using System.IO;

namespace Dipl2
{
    public class MainMenuScreen : MenuScreen
    {
        #region Initialization


        public MainMenuScreen()
            : base("Main Menu")
        {
            // Create our menu entries.
            MenuEntry resumeGameMenuEntry = new MenuEntry("Resume Game");
            MenuEntry playGameMenuEntry = new MenuEntry("Play Game");
            MenuEntry optionsMenuEntry = new MenuEntry("Options");
            MenuEntry exitMenuEntry = new MenuEntry("Exit");

            // Hook up menu event handlers.
            resumeGameMenuEntry.Selected += ResumeGameMenuEntrySelected;
            playGameMenuEntry.Selected += PlayGameMenuEntrySelected;
            optionsMenuEntry.Selected += OptionsMenuEntrySelected;
            exitMenuEntry.Selected += OnCancel;

            // Add entries to the menu.
            if(File.Exists(Constants.saveDirectory + @"\" + Constants.saveFilename))
                MenuEntries.Add(resumeGameMenuEntry);
            MenuEntries.Add(playGameMenuEntry);
            MenuEntries.Add(optionsMenuEntry);
            MenuEntries.Add(exitMenuEntry);
        }


        #endregion

        #region Handle Input

        void ResumeGameMenuEntrySelected(object sender, PlayerIndexEventArgs e)
        {
            GameScreen[] screensToLoad = new GameScreen[3];
            screensToLoad[2] = new GameplayScreen();
            screensToLoad[1] = new GUIScreen();
            screensToLoad[0] = new ParallaxBackground();
            LoadingScreen.Load(ScreenManager, true, e.PlayerIndex,
                   screensToLoad);
            Globals.Reset();
            Autosave.Load();
            Globals.OnGameStateChanged("running");
        }

        void PlayGameMenuEntrySelected(object sender, PlayerIndexEventArgs e)
        {
            GameScreen[] screensToLoad = new GameScreen[3];
            screensToLoad[2] = new GameplayScreen();
            screensToLoad[1] = new GUIScreen();
            screensToLoad[0] = new ParallaxBackground();
            LoadingScreen.Load(ScreenManager, true, e.PlayerIndex,
                   screensToLoad);
            Globals.Reset();
            Globals.OnGameStateChanged("running");
        }


        void OptionsMenuEntrySelected(object sender, PlayerIndexEventArgs e)
        {
            ScreenManager.AddScreen(new OptionsMenuScreen(), e.PlayerIndex);
        }


        protected override void OnCancel(PlayerIndex playerIndex)
        {
            const string message = "Are you sure you want to exit ?";

            MessageBoxScreen confirmExitMessageBox = new MessageBoxScreen(message);

            confirmExitMessageBox.Accepted += ConfirmExitMessageBoxAccepted;

            ScreenManager.AddScreen(confirmExitMessageBox, playerIndex);
        }


        void ConfirmExitMessageBoxAccepted(object sender, PlayerIndexEventArgs e)
        {
            ScreenManager.Game.Exit();
        }


        #endregion
    }
}
