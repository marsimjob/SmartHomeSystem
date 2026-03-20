using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Text;

namespace HobbyRoom
{
    public class Fan : Appliance
    {
        public IFanStrategy Strategy { get; set; }
        public float Degrees {  get; set; }

        public int FanPower { get; set; }

        public void ApplyStrategy()
        {
            Strategy?.AdjustFan(this);
        }
    }
}
