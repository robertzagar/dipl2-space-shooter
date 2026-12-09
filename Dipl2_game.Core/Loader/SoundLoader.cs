using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework.Audio;

namespace Dipl2
{
    public class SoundLoader : ObjectLoader
    {
        private Dictionary<String, SoundEffect> data;

        public SoundLoader()
        {
            data = new Dictionary<string, SoundEffect>();
            LoadAll();
        }

        public SoundEffect GetData(String name)
        {
            return data[name];
        }

        private void LoadAll()
        {
            foreach (string file in AssetHelper.EnumerateFiles(Constants.dataDir + "/Sounds", "*.wav"))
            {
                string name = Path.GetFileNameWithoutExtension(file);
                SoundEffect newSound = AssetHelper.LoadSound(file);
                data.Add(name, newSound);
            }
        }
    }
}
