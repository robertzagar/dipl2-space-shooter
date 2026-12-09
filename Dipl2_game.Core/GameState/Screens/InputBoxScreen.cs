using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;

namespace Dipl2
{
    public class InputBoxScreen : MenuScreen
    {

        private KeyboardState oldKeyboardState = Keyboard.GetState();
        private String textString = "";
        MenuEntry textMenuEntry;

        public InputBoxScreen()
            : base("Enter your name:")
        {
            // Create our menu entries.
            textMenuEntry = new MenuEntry("");
            MenuEntry okMenuEntry = new MenuEntry("OK");

            // Hook up menu event handlers.
            textMenuEntry.Selected += OkMenuEntrySelected;
            okMenuEntry.Selected += OkMenuEntrySelected;

            // Add entries to the menu.
            MenuEntries.Add(textMenuEntry);
            MenuEntries.Add(okMenuEntry);
        }

        void OkMenuEntrySelected(object sender, PlayerIndexEventArgs e)
        {
            LoadingScreen.Load(ScreenManager, false, null, new BackgroundScreen(),
                                                           new HighscoreScreen());
        }

        public override void Update(GameTime gameTime, bool otherScreenHasFocus,
                                                              bool coveredByOtherScreen)
        {
            base.Update(gameTime, otherScreenHasFocus, false);

            KeyboardState currentKeyboardState = Keyboard.GetState();

            Keys[] pressedKeys;
            pressedKeys = currentKeyboardState.GetPressedKeys();

            foreach (Keys key in pressedKeys)
            {
                if (oldKeyboardState.IsKeyUp(key))
                {
                    if (key == Keys.Back) // overflows
                        textString = textString.Remove(textString.Length - 1, 1);
                    else if (key == Keys.Space)
                        textString = textString.Insert(textString.Length, " ");
                    else if (key == Keys.Enter)
                    {
                        Globals.playerName = textString;
                        ExitScreen();
                    }
                    else if (key == Keys.LeftShift || key == Keys.Down || key == Keys.Up || key == Keys.Left || key == Keys.Right)
                    {
                        //donothing
                    }
                    else
                        textString += key.ToString();
                }
            }
            textMenuEntry.Text = textString;
            oldKeyboardState = currentKeyboardState;
        }
    }
}
