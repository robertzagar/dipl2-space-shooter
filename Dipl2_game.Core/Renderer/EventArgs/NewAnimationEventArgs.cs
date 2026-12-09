using System;

namespace Dipl2
{
    public class NewAnimationEventArgs : EventArgs
    {
        public String name;
        public Boolean attached;
        public Entity sender;

        public NewAnimationEventArgs(String newName, Boolean newAttached, Entity newSender)
        {
            name = newName;
            attached = newAttached;
            sender = newSender;
        }
    }
}
