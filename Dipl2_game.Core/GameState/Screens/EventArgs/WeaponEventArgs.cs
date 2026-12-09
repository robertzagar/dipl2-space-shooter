using System;

namespace Dipl2
{
    public class WeaponEventArgs : EventArgs
    {
        public String powerUpName;

        public WeaponEventArgs(String newPowerUpName)
        {
            powerUpName = newPowerUpName;
        }
    }
}
