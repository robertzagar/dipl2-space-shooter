using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Dipl2
{
    public class Level
    {
        public String name;
        public int waves;
        public String boss;
        public List<String> allowedShips;
        public Dictionary<String, float> shipComposition;

        public Level()
        {
            allowedShips = new List<string>();
            shipComposition = new Dictionary<String, float>();
        }
    }
}
