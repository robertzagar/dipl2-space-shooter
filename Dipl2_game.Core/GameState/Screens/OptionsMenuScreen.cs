using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Media;

namespace Dipl2
{
    public class OptionsMenuScreen : MenuScreen
    {
        #region Fields

        MenuEntry resolutionMenuEntry;
        MenuEntry fullScreenMenuEntry;
        MenuEntry volumeMenuEntry;

        static string[] vol = { "20 %", "40 %", "60 %", "80 %", "100 %" };

        static string[] res = { "1280 x 720", "1024 x 768", "1366 x 768", "1280 x 1024", "1440 x 900", "1600 x 1200", "1680 x 1050", "1920 x 1080" };
        static Vector2[] resolutions = 
        {
            new Vector2(1280,720),
            new Vector2(1024,768),
            new Vector2(1366,768),
            new Vector2(1280,1024),
            new Vector2(1440,900),
            new Vector2(1600,1200),
            new Vector2(1680,1050),
            new Vector2(1920,1080)
        };
        static int currentResolution = 0;
        static int currentVolume = 4;

        static bool fullScreen = false;

        #endregion

        #region Initialization


        public OptionsMenuScreen()
            : base("Options")
        {
            // Create our menu entries.
            resolutionMenuEntry = new MenuEntry(string.Empty);
            fullScreenMenuEntry = new MenuEntry(string.Empty);
            volumeMenuEntry = new MenuEntry(string.Empty);

            SetMenuEntryText();

            MenuEntry back = new MenuEntry("Back");

            // Hook up menu event handlers.
            resolutionMenuEntry.Selected += ResolutionMenuEntrySelected;
            fullScreenMenuEntry.Selected += FullScreenMenuEntrySelected;
            volumeMenuEntry.Selected += VolumeMenuEntrySelected;
            back.Selected += OnCancel;
            
            // Add entries to the menu.
            MenuEntries.Add(resolutionMenuEntry);
            MenuEntries.Add(fullScreenMenuEntry);
            MenuEntries.Add(volumeMenuEntry);
            MenuEntries.Add(back);
        }


        void SetMenuEntryText()
        {
            resolutionMenuEntry.Text = "Display Resolution: " + res[currentResolution];
            fullScreenMenuEntry.Text = "Full Screen: " + (fullScreen ? "on" : "off");
            volumeMenuEntry.Text = "Sound Volume: " + vol[currentVolume];
        }


        #endregion

        #region Handle Input


        void ResolutionMenuEntrySelected(object sender, PlayerIndexEventArgs e)
        {
            currentResolution = (currentResolution + 1) % res.Length;
            Constants.viewport = resolutions[currentResolution];
            Constants.onScreenRectangle = new Rectangle(-150, -100, (int)Constants.viewport.X + 300, (int)Constants.viewport.Y + 200);
            SetMenuEntryText();
        }


        void FullScreenMenuEntrySelected(object sender, PlayerIndexEventArgs e)
        {
            fullScreen = !fullScreen;
            Constants.fullScreen = fullScreen;
            SetMenuEntryText();
        }

        void VolumeMenuEntrySelected(object sender, PlayerIndexEventArgs e)
        {
            currentVolume = (currentVolume + 1) % vol.Length;
            Constants.volume = 0.2f * (currentVolume + 1);
            MediaPlayer.Volume = Constants.volume;
            SetMenuEntryText();
        }

        protected override void OnCancel(PlayerIndex playerIndex)
        {
            Renderer.ApplyGraphicSettings();
            base.OnCancel(playerIndex);
        }

        #endregion
    }
}
