using System;

namespace Dipl2
{
    public class MessageEventArgs:EventArgs
    {
        public String message;

        public MessageEventArgs(String newMessage)
        {
            message = newMessage;
        }
    }
}
