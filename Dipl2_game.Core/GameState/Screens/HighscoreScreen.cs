using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Dipl2
{
    public class HighscoreScreen : MenuScreen
    {
        public MenuEntry[] entries = new MenuEntry[10];
        private int[] scores = new int[10];
        private String[] names = new String[10];
        private string space = "          ";

        
        public HighscoreScreen() : base("Highscores")
        {

            Load();
            AddAndSave();
            Load();
        }

        private void AddAndSave()
        {
            int place = 0;
            for (int i = 9; i >= 0; i--)
            {
                if (Globals.currentScore > scores[i])
                    place = i;
            }
            for (int i = 9; i >= place; i--)
            {
                if (i == place)
                {
                    names[i] = Globals.playerName;
                    scores[i] = Globals.currentScore;
                }
                else
                {
                    names[i] = names[i-1];
                    scores[i] = scores[i-1];
                }

            }

            String path = Constants.saveDirectory + @"\" + Constants.highscoreFilename;
            System.IO.Directory.CreateDirectory(Constants.saveDirectory);
            FileStream stream = new FileStream(path, FileMode.Create);
            BinaryWriter writer = new BinaryWriter(stream);
            for (int i = 0; i < 10; i++)
            {
                writer.Write(names[i]);
                writer.Write(scores[i]);
            }
            writer.Close();

        }
        private void Load()
        {
            String path = Constants.saveDirectory + @"\" + Constants.highscoreFilename;
            if (File.Exists(path))
            {
                FileStream stream = new FileStream(path, FileMode.Open);
                BinaryReader reader = new BinaryReader(stream);
                String name = "";
                int score = 0;
                MenuEntries.Clear();
                for (int i = 0; i < 10; i++)
                {
                    name = reader.ReadString();
                    score = reader.ReadInt32();
                    entries[i] = new MenuEntry(name + space + score.ToString());
                    entries[i].Selected += OkMenuEntrySelected;
                    MenuEntries.Add(entries[i]);
                    scores[i] = score;
                    names[i] = name;
                }
                reader.Close();
            }
            else
            {
                MenuEntries.Clear();
                for (int i = 0; i < 10; i++)
                {
                    names[i] = "None";
                    scores[i] = 0;
                    entries[i] = new MenuEntry(names[i] + space + scores[i].ToString());
                    entries[i].Selected += OkMenuEntrySelected;
                    MenuEntries.Add(entries[i]);
                }
            }
        }

        override protected void OnCancel(PlayerIndex playerIndex)
        {
            LoadingScreen.Load(ScreenManager, false, null, new BackgroundScreen(),
                                               new MainMenuScreen());
        }

        void OkMenuEntrySelected(object sender, PlayerIndexEventArgs e)
        {
            LoadingScreen.Load(ScreenManager, false, null, new BackgroundScreen(),
                                                           new MainMenuScreen());
        }
    }
}
