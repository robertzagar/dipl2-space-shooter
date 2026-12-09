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
    public class LevelGenerator : Microsoft.Xna.Framework.GameComponent
    {
        float delayBetweenShips;
        float delayBetweenWaves;
        Level levelInfo;
        Wave wave;
        Boolean waveActive;

        public LevelGenerator(Game game)
            : base(game)
        {

        }

        public override void Initialize()
        {
            delayBetweenShips = 0f;
            delayBetweenWaves = 0f;
            waveActive = false;
            base.Initialize();
        }

        public override void Update(GameTime gameTime)
        {
            float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;
            delayBetweenShips += elapsed;
            delayBetweenWaves += elapsed;

            // if new level started
            if (Globals.currentWave == 0 && delayBetweenWaves > 3f)
            {
                levelInfo = Globals.loader.level.GetData("level" + Convert.ToString(Globals.currentLevel));

                Autosave.Save();
                GUIScreen.OnMessage("Level: " + Globals.localLevel + ", autosaved progress.");
                Globals.currentWave++;
            }
            // start new wave
            if (Globals.currentWave != 0 && !waveActive && Globals.currentWave < levelInfo.waves && Scene.isEmpty() && delayBetweenWaves > 6f)
            {
                GUIScreen.OnMessage("Wave: " + Globals.currentWave);
                wave = generateWave();
                delayBetweenShips = 0f;
                delayBetweenWaves = 0f;
                waveActive = true;
            }
            //boss wave
            else if (Globals.currentWave != 0 && !waveActive && Globals.currentWave == levelInfo.waves && Scene.isEmpty() && delayBetweenWaves > 6f)
            {
                GUIScreen.OnMessage("Large ship aproaching !");
                Ship ship = new Ship();
                ship = (Ship)Globals.loader.ship.GetData(levelInfo.boss).Clone();
                ship.Position = new Vector2(Constants.viewport.X + 100, Constants.viewport.Y / 2 - 100);
                ship.Speed = ship.MaxSpeed;
                ship.Direction = new Vector2(-1, 0);
                ship.LaunchShip();
                delayBetweenShips = 0f;
                delayBetweenWaves = 0f;
                waveActive = true;
            }

            // wave active
            if (waveActive && (Globals.currentWave < levelInfo.waves))
            {

                // check if any ships left in wave
                // if 0 set globaldelay till next wave starts
                if (wave.isEmpty() && Scene.isEmpty() && delayBetweenWaves > 4f)
                {
                    waveActive = false;
                    delayBetweenWaves = 0f;
                    Globals.currentWave++;
                }
                // add next subwave if delay passed
                else
                {
                    Ship ship;
                    List<WaveShip> removeList = new List<WaveShip>();
                    foreach (WaveShip sh in wave.ship)
                    {
                        if (delayBetweenShips > sh.delay)
                        {
                            ship = new Ship();
                            ship = (Ship)Globals.loader.ship.GetData(sh.name).Clone();
                            ship.Position = sh.startingPosition;
                            ship.Speed = ship.MaxSpeed;
                            ship.Direction = sh.direction;
                            ship.LaunchShip();
                            removeList.Add(sh);
                        }
                    }
                    foreach (WaveShip sh in removeList)
                        wave.RemoveShip(sh);
                }
            }
            else if (waveActive && (Globals.currentWave == levelInfo.waves) && delayBetweenShips > 10f)
            {
                if (Scene.isEmpty())
                {
                    GUIScreen.OnMessage("Level Completed");
                    Globals.currentWave = 0;
                    if (Globals.loader.level.Count() < (Globals.currentLevel + 1))
                        Globals.currentLevel = 1;
                    else
                        Globals.currentLevel++;
                    Globals.localLevel++;
                    delayBetweenWaves = 0f;
                    waveActive = false;
                }
            }

            base.Update(gameTime);
        }

        // generate new wave
        private Wave generateWave()
        {
            Wave newWave = new Wave();
            WavePosition wavePosition;

            //most of this stuff goes to xml, as well as delays between waves etc.
            int minWaveSize = 3;
            int maxWaveSize = 12;

            int waveSize = Globals.random.Next(minWaveSize, maxWaveSize + 1);

            int chance;
            float total = 0f;
            int subwaveSize;
            int subWaveCount = 0;
            WaveShip waveShip;
            while (waveSize != 0)
            {
                wavePosition = new WavePosition(false);
                subwaveSize = Globals.random.Next(1, 6);
                if (subwaveSize >= waveSize)
                {
                    subwaveSize = waveSize;
                    waveSize = 0;
                }
                else
                    waveSize = waveSize - subwaveSize;

                for (int x = 0; x < subwaveSize; x++)
                {
                    chance = Globals.random.Next(0, 100);
                    total = 0f;
                    foreach (String name in levelInfo.allowedShips)
                    {
                        total = total + levelInfo.shipComposition[name];
                        if (total >= (float)(chance / 100.0f))
                        {
                            waveShip = new WaveShip();
                            waveShip.name = name;
                            waveShip.startingPosition = wavePosition.placeShip();
                            waveShip.delay = (float)(subWaveCount * 3);
                            waveShip.direction = GetDirection(waveShip.startingPosition, wavePosition.convertPosition(Globals.random.Next(1, 6), false));
                            newWave.AddShip(waveShip);
                            break;
                        }
                    }
                }
                subWaveCount++;
            }

            return newWave;
        }

        // input position and target position
        // output normalized direction vector
        private Vector2 GetDirection(Vector2 origin, Vector2 target)
        {
            Vector2 result;
            result = target - origin;
            result.Normalize();
            return result;
        }

        // makes sure ships aren't placed in the same place on screen
        private struct WavePosition
        {
            public Boolean top;
            public Boolean topmiddle;
            public Boolean middle;
            public Boolean bottommiddle;
            public Boolean bottom;

            public WavePosition(Boolean set)
            {
                top = set;
                topmiddle = set;
                middle = set;
                bottommiddle = set;
                bottom = set;
            }

            public Vector2 placeShip()
            {
                bool placed = false;
                int rnd;
                while (!placed)
                {
                    rnd = Globals.random.Next(1, 6);
                    switch (rnd)
                    {
                        case 1: if (!top) { top = true; placed = true; return convertPosition(rnd, true); }
                            else { }
                            break;
                        case 2: if (!topmiddle) { topmiddle = true; placed = true; return convertPosition(rnd, true); }
                            else { }
                            break;
                        case 3: if (!middle) { middle = true; placed = true; return convertPosition(rnd, true); }
                            else { }
                            break;
                        case 4: if (!bottommiddle) { bottommiddle = true; placed = true; return convertPosition(rnd, true); }
                            else { }
                            break;
                        case 5: if (!bottom) { bottom = true; placed = true; return convertPosition(rnd, true); }
                            else { }
                            break;
                    }
                }
                return Vector2.Zero;
            }

            public Vector2 convertPosition(int pos, Boolean entry)
            {
                int unit = (int)(Constants.viewport.Y / 5);
                float xPosition;
                if (entry)
                    xPosition = Constants.viewport.X + 100;
                else
                    xPosition = 0;

                return new Vector2(xPosition, ((pos - 1) * unit) + (unit / 2));
            }
        }

        public void Reset()
        {
            Globals.currentWave = 0;
            delayBetweenShips = 0f;
            waveActive = false;
        }
    }
}
