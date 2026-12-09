using System;

namespace Dipl2
{
    public class HealthEventArgs : EventArgs
    {
        public PlayerShip playerShip;

        public HealthEventArgs(PlayerShip newPlayerShip)
        {
            playerShip = newPlayerShip;
        }
    }
}