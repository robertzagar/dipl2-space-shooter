using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework;

namespace Dipl2
{
    public struct WaveShip
    {
        public String name;
        public float delay;
        public Vector2 startingPosition;
        public Vector2 direction;
    }
    public class Wave
    {
        public List<WaveShip> ship;

        public Wave()
        {
            ship = new List<WaveShip>();
        }

        public WaveShip GetNext()
        {
            WaveShip nextShip;

            nextShip = ship.First();
            foreach (WaveShip sh in ship)
            {
                if (sh.delay < nextShip.delay)
                    nextShip = sh;
            }
            return nextShip;
        }

        public Boolean isEmpty()
        {
            if (ship.Count() > 0)
                return false;
            else
                return true;
        }

        public void RemoveShip(WaveShip sh)
        {
            ship.Remove(sh);
        }

        public void AddShip(WaveShip sh)
        {
            ship.Add(sh);
        }
    }
}
