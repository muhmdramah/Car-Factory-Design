using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Car_Factory_Design
{
    public interface IEngine
    {
        int InternalSpeed { get; }
        void Increase();
        void Decrease();
        void UpdateSpeed(int speed);
    }
}
