using System;

namespace Dipl2
{
    public class GlobalEventArgs : EventArgs
    {
        public String status;

        public GlobalEventArgs(String newStatus)
        {
            status = newStatus;
        }
    }
}