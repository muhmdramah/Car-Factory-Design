using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Car_Factory_Design
{
    public class GasolineEngine : IEngine
    {
        public int InternalSpeed { get; private set; }
        public void Increase() => InternalSpeed++;
        public void Decrease() => InternalSpeed--;

        public void UpdateSpeed(int speed)
        {
            while (InternalSpeed < speed) Increase();
            while (InternalSpeed > speed) Decrease();
            Console.WriteLine($"[GasolineEngine] Internal speed synced to: {InternalSpeed}");
        }
    }
}
