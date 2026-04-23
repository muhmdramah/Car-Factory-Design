    using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Car_Factory_Design
{
    public class MixedHybridEngine : IEngine
    {
        private readonly GasolineEngine _gas = new GasolineEngine();
        private readonly ElectronicEngine _electric = new ElectronicEngine();
        public int InternalSpeed { get; private set; }

        public void Increase() => InternalSpeed++;
        public void Decrease() => InternalSpeed--;

        public void UpdateSpeed(int speed)
        {
            // Internal state sync
            while (InternalSpeed < speed) Increase();
            while (InternalSpeed > speed) Decrease();

            // Strategy: Electric < 50, Gas >= 50
            if (speed < 50)
            {
                Console.Write("[Hybrid Mode: Electric] ");
                _electric.UpdateSpeed(speed);
                _gas.UpdateSpeed(0); // Gas is optimized to stay off
            }
            else
            {
                Console.Write("[Hybrid Mode: Gasoline] ");
                _gas.UpdateSpeed(speed);
                _electric.UpdateSpeed(0); // Electric is optimized to stay off
            }
        }
    }
}
