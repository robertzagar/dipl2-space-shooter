using System;
using Microsoft.Xna.Framework;

namespace Dipl2
{
    public class GuiWeaponStatus
    {
        public String currentWeapon;
        public int level;

        public GuiWeaponStatus()
        {
        }

        public GuiWeaponStatus(String weapon, int lvl)
        {
            currentWeapon = weapon;
            level = lvl;
        }
    }
}
