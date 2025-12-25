using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubmarinesGame
{
    public class Location
    {
        public int X { get; set; }
        public int Y { get; set; }
        public bool Value { get; set; }

        public bool IsHit { get; set; } = false;
    }
}
