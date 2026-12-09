using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;

namespace Dipl2
{
    public static class AssetHelper
    {
        private static List<string> _manifest;

        public static string Normalize(string path) => path.Replace('\\', '/');

        public static Stream OpenStream(string relativePath)
        {
            return TitleContainer.OpenStream(Normalize(relativePath));
        }

        public static XmlDocument LoadXml(string relativePath)
        {
            XmlDocument doc = new XmlDocument();
            using (Stream s = OpenStream(relativePath))
            using (MemoryStream ms = new MemoryStream())
            {
                s.CopyTo(ms);
                ms.Position = 0;
                doc.Load(ms);
            }
            return doc;
        }

        public static Texture2D LoadTexture(string relativePath)
        {
            string norm = Normalize(relativePath);
#if BLAZORGL
            string assetName = norm.StartsWith("Content/", StringComparison.OrdinalIgnoreCase)
                ? norm.Substring("Content/".Length)
                : norm;
            if (assetName.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                assetName = assetName.Substring(0, assetName.Length - 4);
            return Renderer.content.Load<Texture2D>(assetName);
#else
            try
            {
                using (Stream s = OpenStream(norm))
                using (MemoryStream ms = new MemoryStream())
                {
                    s.CopyTo(ms);
                    ms.Position = 0;
                    return Texture2D.FromStream(Renderer.graphics.GraphicsDevice, ms);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed loading texture: " + norm + " -> " + ex.Message, ex);
            }
#endif
        }

        public static SoundEffect LoadSound(string relativePath)
        {
            string norm = Normalize(relativePath);
#if BLAZORGL
            string assetName = norm.StartsWith("Content/", StringComparison.OrdinalIgnoreCase)
                ? norm.Substring("Content/".Length)
                : norm;
            if (assetName.EndsWith(".wav", StringComparison.OrdinalIgnoreCase))
                assetName = assetName.Substring(0, assetName.Length - 4);
            return Renderer.content.Load<SoundEffect>(assetName);
#else
            try
            {
                using (Stream s = OpenStream(norm))
                using (MemoryStream ms = new MemoryStream())
                {
                    s.CopyTo(ms);
                    ms.Position = 0;
                    return SoundEffect.FromStream(ms);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed loading sound: " + norm + " -> " + ex.Message, ex);
            }
#endif
        }

        public static IEnumerable<string> EnumerateFiles(string relativeFolder, string searchPattern)
        {
            string normFolder = Normalize(relativeFolder).TrimEnd('/');
            string ext = searchPattern.Replace("*", "").ToLowerInvariant();

            if (Directory.Exists(normFolder))
            {
                return Directory.EnumerateFiles(normFolder, searchPattern)
                                .Select(Normalize);
            }

            if (_manifest == null)
            {
                _manifest = new List<string>();
                using (Stream s = OpenStream("Content/manifest.txt"))
                using (StreamReader reader = new StreamReader(s))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        line = Normalize(line.Trim());
                        if (!string.IsNullOrEmpty(line))
                            _manifest.Add(line);
                    }
                }
            }

            string prefix = normFolder + "/";
            return _manifest.Where(p => p.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)
                                     && p.EndsWith(ext, StringComparison.OrdinalIgnoreCase));
        }
    }
}
