using Microsoft.Xna.Framework.Media;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Dipl2
{
    public class MusicLoader : ObjectLoader
    {
        private Dictionary<String, Song> data;

        public MusicLoader()
        {
            data = new Dictionary<string, Song>();
            LoadAll();
        }

        public Song GetSong(String name)
        {
            return data[name];
        }

        public int GetMax(String type)
        {
            String key = "0";
            int x = 0;
            while (data.ContainsKey(type + key))
            {
                x++;
                key = x.ToString();
            }
            return x;
        }

        private void LoadAll()
        {
            bool isWindowsDX = typeof(Song).Assembly.GetName().Name.Contains("WindowsDX")
                               || AppDomain.CurrentDomain.GetAssemblies().Any(a => a.GetName().Name.Contains("SharpDX"));

            string ext = isWindowsDX ? "*.mp3" : "*.ogg";

            foreach (string file in AssetHelper.EnumerateFiles(Constants.dataDir + "/Music", ext))
            {
                string name = Path.GetFileNameWithoutExtension(file);
                Uri uri = Directory.Exists(AssetHelper.Normalize(Constants.dataDir))
                    ? new Uri(Path.Combine(Directory.GetCurrentDirectory(), file))
                    : new Uri(AssetHelper.Normalize(file), UriKind.Relative);

                Song song = Song.FromUri(name, uri);
                data.Add(name, song);
            }
        }
    }
}
