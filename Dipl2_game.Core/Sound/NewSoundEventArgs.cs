using System;

namespace Dipl2
{
    public class NewSoundEventArgs:EventArgs
    {
        public String type;

        public NewSoundEventArgs(String newType)
        {
            type = newType;
        }
    }
}
