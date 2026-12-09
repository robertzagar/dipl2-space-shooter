using System;
using System.IO;
using Microsoft.Xna.Framework.Content;

namespace Dipl2
{
    public class CrossPlatformContentManager : ContentManager
    {
        public CrossPlatformContentManager(IServiceProvider serviceProvider, string rootDirectory)
            : base(serviceProvider, rootDirectory) { }

        protected override Stream OpenStream(string assetName)
        {
            string normalized = assetName.Replace('\\', '/');
            if (string.IsNullOrEmpty(RootDirectory) && !normalized.StartsWith("Content/", StringComparison.OrdinalIgnoreCase))
            {
                normalized = "Content/" + normalized;
            }
            return base.OpenStream(normalized);
        }
    }
}
