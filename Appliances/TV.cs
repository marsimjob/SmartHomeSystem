using System;
using System.Collections.Generic;
using System.Text;

namespace HobbyRoom
{
    public enum TVMode
    {
        Movie,
        Game,
        Sports
    }
    public class TV : Appliance
    {
        public int Volume { get; set; }
        public int Channel { get; set; }

        public TVMode CurrentMode {  get; set; }

        public void ChangeChannel(int channel)
        {
            this.Channel = channel; 
        }
        public void ChangeMode(TVMode mode)
        {
            this.CurrentMode = mode;
        }
        public void AdjustVolume(int amount)
        {
            Volume = Math.Clamp(Volume + amount, 0, 100);
        }
    }
}
