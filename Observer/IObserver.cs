using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace HobbyRoom
{
    public interface IObserver
    {
        public void Update(string message);
    }
}
