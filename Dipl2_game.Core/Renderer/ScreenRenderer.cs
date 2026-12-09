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
    public delegate void ScreensChangedEventHandler(object sender, ScreensChangedEventArgs e);

    public class ScreenRenderer : Microsoft.Xna.Framework.GameComponent
    {
        public static event ScreensChangedEventHandler ScreensChanged;
        BackgroundScreenRenderer backgroundScreenRenderer;
        ParallaxBackgroundScreenRenderer parallaxBackgroundScreenRenderer;
        LoaderScreenRenderer loaderScreenRenderer;
        LoadingScreenRenderer loadingScreenRenderer;
        MenuScreenRenderer menuScreenRenderer;
        MessageBoxScreenRenderer messageBoxScreenRenderer;
        GameplayScreenRenderer gameplayScreenRenderer;
        GUIScreenRenderer guiScreenRenderer;

        public ScreenRenderer(Game game)
            : base(game)
        {
            backgroundScreenRenderer = new BackgroundScreenRenderer(game);
            Game.Components.Add(backgroundScreenRenderer);
            backgroundScreenRenderer.DrawOrder = 1;

            parallaxBackgroundScreenRenderer = new ParallaxBackgroundScreenRenderer(game);
            Game.Components.Add(parallaxBackgroundScreenRenderer);
            parallaxBackgroundScreenRenderer.DrawOrder = 1;

            loaderScreenRenderer = new LoaderScreenRenderer(game);
            Game.Components.Add(loaderScreenRenderer);
            loaderScreenRenderer.DrawOrder = 0;

            loadingScreenRenderer = new LoadingScreenRenderer(game);
            Game.Components.Add(loadingScreenRenderer);
            loadingScreenRenderer.DrawOrder = 2;

            menuScreenRenderer = new MenuScreenRenderer(game);
            Game.Components.Add(menuScreenRenderer);
            menuScreenRenderer.DrawOrder = 3;

            messageBoxScreenRenderer = new MessageBoxScreenRenderer(game);
            Game.Components.Add(messageBoxScreenRenderer);
            messageBoxScreenRenderer.DrawOrder = 7;

            gameplayScreenRenderer = new GameplayScreenRenderer(game);
            Game.Components.Add(gameplayScreenRenderer);
            gameplayScreenRenderer.DrawOrder = 5;

            guiScreenRenderer = new GUIScreenRenderer(game);
            Game.Components.Add(guiScreenRenderer);
            guiScreenRenderer.DrawOrder = 6;
        }

        public override void Initialize()
        {
            ScreensChanged += ActiveScreensChanged;
            base.Initialize();
        }

        public override void Update(GameTime gameTime)
        {

            base.Update(gameTime);
        }

        public static void OnScreensChanged(String type, GameScreen screen)
        {
            if (ScreensChanged != null)
            {
                ScreensChanged(null, new ScreensChangedEventArgs(type, screen));
            }
        }

        public void ActiveScreensChanged(object sender, ScreensChangedEventArgs eventArgs)
        {
            GameScreen screen = eventArgs.screen;
            if (eventArgs.type == "add")
            {
                if (screen is LoaderScreen)
                {
                    loaderScreenRenderer.Enabled = true;
                    loaderScreenRenderer.Visible = true;
                    loaderScreenRenderer.screens.Add((LoaderScreen)screen);
                }
                else if (screen is BackgroundScreen)
                {
                    backgroundScreenRenderer.Enabled = true;
                    backgroundScreenRenderer.Visible = true;
                    backgroundScreenRenderer.screens.Add((BackgroundScreen)screen);
                }
                else if (screen is ParallaxBackground)
                {
                    parallaxBackgroundScreenRenderer.Enabled = true;
                    parallaxBackgroundScreenRenderer.Visible = true;
                    parallaxBackgroundScreenRenderer.screens.Add((ParallaxBackground)screen);
                }
                else if (screen is LoadingScreen)
                {
                    loadingScreenRenderer.Enabled = true;
                    loadingScreenRenderer.Visible = true;
                    loadingScreenRenderer.screens.Add((LoadingScreen)screen);
                }
                else if (screen is MenuScreen)
                {
                    menuScreenRenderer.Enabled = true;
                    menuScreenRenderer.Visible = true;
                    menuScreenRenderer.screens.Add((MenuScreen)screen);
                }
                else if (screen is MessageBoxScreen)
                {
                    messageBoxScreenRenderer.Enabled = true;
                    messageBoxScreenRenderer.Visible = true;
                    messageBoxScreenRenderer.screens.Add((MessageBoxScreen)screen);
                }
                else if (screen is GameplayScreen)
                {
                    gameplayScreenRenderer.Enabled = true;
                    gameplayScreenRenderer.Visible = true;
                    gameplayScreenRenderer.screens.Add((GameplayScreen)screen);
                }
                else if (screen is GUIScreen)
                {
                    guiScreenRenderer.Enabled = true;
                    guiScreenRenderer.Visible = true;
                    guiScreenRenderer.screens.Add((GUIScreen)screen);
                }
            }
            else if (eventArgs.type == "remove")
            {
                if (screen is LoaderScreen)
                {
                    loaderScreenRenderer.screens.Remove((LoaderScreen)screen);
                    if (loaderScreenRenderer.screens.Count() == 0)
                    {
                        loaderScreenRenderer.Enabled = false;
                        loaderScreenRenderer.Visible = false;
                    }
                }
                else if (screen is BackgroundScreen)
                {
                    backgroundScreenRenderer.screens.Remove((BackgroundScreen)screen);
                    if (backgroundScreenRenderer.screens.Count() == 0)
                    {
                        backgroundScreenRenderer.Enabled = false;
                        backgroundScreenRenderer.Visible = false;
                    }
                }
                else if (screen is ParallaxBackground)
                {
                    parallaxBackgroundScreenRenderer.screens.Remove((ParallaxBackground)screen);
                    if (parallaxBackgroundScreenRenderer.screens.Count() == 0)
                    {
                        parallaxBackgroundScreenRenderer.Enabled = false;
                        parallaxBackgroundScreenRenderer.Visible = false;
                    }
                }
                else if (screen is LoadingScreen)
                {

                    loadingScreenRenderer.screens.Remove((LoadingScreen)screen);
                    if (loadingScreenRenderer.screens.Count == 0)
                    {
                        loadingScreenRenderer.Enabled = false;
                        loadingScreenRenderer.Visible = false;
                    }
                }
                else if (screen is MenuScreen)
                {
                    menuScreenRenderer.screens.Remove((MenuScreen)screen);
                    if (menuScreenRenderer.screens.Count == 0)
                    {
                        menuScreenRenderer.Enabled = false;
                        menuScreenRenderer.Visible = false;
                    }
                }
                else if (screen is MessageBoxScreen)
                {
                    messageBoxScreenRenderer.screens.Remove((MessageBoxScreen)screen);
                    if (messageBoxScreenRenderer.screens.Count == 0)
                    {
                        messageBoxScreenRenderer.Enabled = false;
                        messageBoxScreenRenderer.Visible = false;
                    }
                }
                else if (screen is GameplayScreen)
                {
                    gameplayScreenRenderer.screens.Remove((GameplayScreen)screen);
                    if (gameplayScreenRenderer.screens.Count == 0)
                    {
                        gameplayScreenRenderer.Enabled = false;
                        gameplayScreenRenderer.Visible = false;
                    }
                }
                else if (screen is GUIScreen)
                {
                    guiScreenRenderer.screens.Remove((GUIScreen)screen);
                    if (guiScreenRenderer.screens.Count == 0)
                    {
                        guiScreenRenderer.Enabled = false;
                        guiScreenRenderer.Visible = false;
                    }
                }
            }
        }


    }
}
