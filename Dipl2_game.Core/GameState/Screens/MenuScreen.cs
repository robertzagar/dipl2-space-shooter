using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input.Touch;

namespace Dipl2
{
    public abstract class MenuScreen : GameScreen
    {
        #region Fields

        public List<MenuEntry> menuEntries = new List<MenuEntry>();
        public int selectedEntry = 0;
        public string menuTitle;

        #endregion

        #region Properties

        protected IList<MenuEntry> MenuEntries
        {
            get { return menuEntries; }
        }

        #endregion

        #region Initialization

        public MenuScreen(string menuTitle)
        {
            this.menuTitle = menuTitle;

            TransitionOnTime = TimeSpan.FromSeconds(0.5);
            TransitionOffTime = TimeSpan.FromSeconds(0.5);
        }

        #endregion

        #region Handle Input

        public override void HandleInput(InputState input)
        {
            if (input.IsMenuUp(ControllingPlayer))
            {
                selectedEntry--;
                if (selectedEntry < 0)
                    selectedEntry = menuEntries.Count - 1;
            }

            if (input.IsMenuDown(ControllingPlayer))
            {
                selectedEntry++;
                if (selectedEntry >= menuEntries.Count)
                    selectedEntry = 0;
            }

            PlayerIndex playerIndex;

            if (input.IsMenuSelect(ControllingPlayer, out playerIndex))
            {
                OnSelectEntry(selectedEntry, playerIndex);
            }
            else if (input.IsMenuCancel(ControllingPlayer, out playerIndex))
            {
                OnCancel(playerIndex);
            }
            else if (input.TapPosition.HasValue && Globals.loader != null && Globals.loader.font != null)
            {
                bool isTouch = TouchPanel.GetCapabilities().IsConnected;
                Vector2 tap = input.TapPosition.Value;
                float spacing = Globals.loader.font[0].LineSpacing * (isTouch ? 3.0f : 1.0f);

                for (int i = 0; i < menuEntries.Count; i++)
                {
                    float top = menuEntries[i].Position.Y - 15f;
                    float bottom = menuEntries[i].Position.Y + spacing + 15f;

                    if (tap.Y >= top && tap.Y <= bottom)
                    {
                        selectedEntry = i;
                        OnSelectEntry(i, ControllingPlayer ?? PlayerIndex.One);
                        break;
                    }
                }
            }
        }

        protected virtual void OnSelectEntry(int entryIndex, PlayerIndex playerIndex)
        {
            menuEntries[entryIndex].OnSelectEntry(playerIndex);
        }

        protected virtual void OnCancel(PlayerIndex playerIndex)
        {
            ExitScreen();
        }

        protected void OnCancel(object sender, PlayerIndexEventArgs e)
        {
            OnCancel(e.PlayerIndex);
        }

        #endregion

        #region Update

        public override void Update(GameTime gameTime, bool otherScreenHasFocus,
                                                       bool coveredByOtherScreen)
        {
            base.Update(gameTime, otherScreenHasFocus, coveredByOtherScreen);

            for (int i = 0; i < menuEntries.Count; i++)
            {
                bool isSelected = IsActive && (i == selectedEntry);
                menuEntries[i].Update(this, isSelected, gameTime);
            }
        }

        #endregion
    }
}
