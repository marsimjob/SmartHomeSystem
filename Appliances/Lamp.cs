using System;
using System.Collections.Generic;
using System.Text;

public enum LightMode
{
    Warm,
    Cold,
    LED
}
namespace HobbyRoom
{
    public class Lamp : Appliance
    {
        public LightMode CurentMode {  get; set; }
    }
}
