using System;
using Microsoft.Xna.Framework;

namespace Dipl2
{
    public delegate void MessageEventHandler(object sender, MessageEventArgs e);
    public delegate void HealthEventHandler(object sender, HealthEventArgs e);
    public delegate void WeaponEventHandler(object sender, WeaponEventArgs e);

    public class GUIScreen : GameScreen
    {
        float messageShownOnScreen;
        public String message;
        public static event MessageEventHandler Message;
        public static event HealthEventHandler Health;
        public static event WeaponEventHandler Weapon;

        public GuiScreenBar hpBar;
        public GuiScreenBar apBar;
        public GuiScreenBar spBar;

        public GuiScreenLabel scoreLabel;
        public GuiScreenLabel levelWaveLabel;
        public GuiScreenLabel dolarSignLabel;

        public GuiWeaponStatus weaponStatusDisplay;

        public static void OnMessage(String message)
        {
            if (Message != null)
            {
                Message(null, new MessageEventArgs(message));
            }
        }

        public static void OnHealthChange(PlayerShip playerShip)
        {
            if (Health != null)
            {
                Health(null, new HealthEventArgs(playerShip));
            }
        }

        public static void OnWeaponChange(String powerUpName)
        {
            if (Weapon != null)
            {
                Weapon(null, new WeaponEventArgs(powerUpName));
            }
        }

        public GUIScreen()
        {
            Message += newMessage;
            messageShownOnScreen = 0f;
            message = "";

            Health += HealthChanged;
            hpBar = new GuiScreenBar(new Rectangle(20, (int)Constants.viewport.Y - 35, 240, 15), Globals.loader.player.GetData().MaxHull, Globals.loader.player.GetData().MaxHull);
            apBar = new GuiScreenBar(new Rectangle(20, (int)Constants.viewport.Y - 55, 240, 15), Globals.loader.player.GetData().MaxHull, Globals.loader.player.GetData().MaxHull);
            spBar = new GuiScreenBar(new Rectangle(20, (int)Constants.viewport.Y - 75, 240, 15), Globals.loader.player.GetData().MaxHull, Globals.loader.player.GetData().MaxHull);

            scoreLabel = new GuiScreenLabel("", new Vector2(Constants.viewport.X / 2, 20));
            dolarSignLabel = new GuiScreenLabel("$", new Vector2(Constants.viewport.X / 2 - 17, 20));
            levelWaveLabel = new GuiScreenLabel("", new Vector2(Constants.viewport.X - 200, 20));

            Weapon += WeaponChanged;
            weaponStatusDisplay = new GuiWeaponStatus("gauss", Globals.loader.player.GetData().BulletLevel);

        }

        public override void Update(GameTime gameTime, bool otherScreenHasFocus,
                                                       bool coveredByOtherScreen)
        {
            if (message != "")
            {
                float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;
                messageShownOnScreen += elapsed;
                if (messageShownOnScreen > 3.0f)
                    message = "";
            }

            scoreLabel.text = Globals.currentScore.ToString();
            levelWaveLabel.text = "Level: " + Globals.localLevel.ToString() + " - " + "Wave: " + Globals.currentWave + @"/" + Globals.loader.level.GetData("level" + Globals.currentLevel).waves;
            dolarSignLabel.position.X = scoreLabel.adjustment - 8;

            base.Update(gameTime, otherScreenHasFocus, false);
        }

        public void newMessage(object sender, MessageEventArgs eventArgs)
        {
            message = "";
            messageShownOnScreen = 0f;
            message = eventArgs.message;
        }

        public void HealthChanged(object sender, HealthEventArgs eventArgs)
        {
            hpBar.maxValue = eventArgs.playerShip.MaxHull;
            hpBar.value = eventArgs.playerShip.Hull;
            hpBar.Update();

            apBar.maxValue = eventArgs.playerShip.MaxArmor;
            apBar.value = eventArgs.playerShip.Armor;
            apBar.Update();

            spBar.maxValue = eventArgs.playerShip.MaxShield;
            spBar.value = eventArgs.playerShip.Shield;
            spBar.Update();
        }

        public void WeaponChanged(object sender, WeaponEventArgs eventArgs)
        {
            if (eventArgs.powerUpName != "null")
                weaponStatusDisplay.currentWeapon = eventArgs.powerUpName;
            weaponStatusDisplay.level = Globals.loader.player.GetData().BulletLevel;
        }
    }
}