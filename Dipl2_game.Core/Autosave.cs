using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace Dipl2
{
    class Autosave
    {

        public static void Save()
        {
            String path = Constants.saveDirectory + @"\" + Constants.saveFilename;
            System.IO.Directory.CreateDirectory(Constants.saveDirectory);
            FileStream stream = new FileStream(path, FileMode.Create);
            BinaryWriter writer = new BinaryWriter(stream);
            writer.Write(Globals.currentLevel);
            writer.Write(Globals.localLevel);
            writer.Write(Globals.currentScore);
            writer.Write(Globals.loader.player.GetData().Bullet);
            writer.Write(Globals.loader.player.GetData().BulletLevel);
            writer.Close();
        }

        public static void Load()
        {
            String path = Constants.saveDirectory + @"\" + Constants.saveFilename;
            FileStream stream = new FileStream(path, FileMode.Open);
            BinaryReader reader = new BinaryReader(stream);
            Globals.currentLevel = reader.ReadInt32();
            Globals.localLevel = reader.ReadInt32();
            Globals.currentScore = reader.ReadInt32();
            Globals.loader.player.GetData().Bullet = reader.ReadString();
            Globals.loader.player.GetData().BulletLevel = reader.ReadInt32();
            reader.Close();
        }

    }
}
