using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework;

namespace Dipl2
{
    public delegate void GlobalEventHandler(object sender, GlobalEventArgs e);

    public static class Globals
    {
        public static Loader loader;

        public static Random random = new Random();

        public static Boolean gameIsRunning = false;
        public static Boolean gameIsPaused = false;
        public static Boolean gameIsEnding = false;
        public static float timeToGameOver = 0f;
        public static int currentLevel = 1;
        public static int localLevel = 1;
        public static int currentWave = 0;
        public static int currentScore = 0;
        public static String playerName = "";

        public static event GlobalEventHandler GameStateChanged;

        public static void OnGameStateChanged(String status)
        {
            if (GameStateChanged != null)
            {
                GameStateChanged(null, new GlobalEventArgs(status));
            }
        }


        public static void Reset()
        {
            gameIsRunning = false;
            gameIsPaused = false;
            gameIsEnding = false;
            timeToGameOver = 0f;
            currentLevel = 1;
            currentScore = 0;
            Scene.Clean();
            loader.player.GetData().Init();
        }
    }
}
