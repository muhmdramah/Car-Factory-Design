using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Car_Factory_Design
{
    public class Car
    {
        public IEngine Engine { get; set; }
        public int CurrentSpeeed { get; private set; } = 0;
        public bool IsRunning { get; private set; } = false;

        public Car(IEngine engine)
        {
            Engine = engine;
        }

        public void Start()
        {
            IsRunning = true;
            CurrentSpeeed = 0;
            Engine.UpdateSpeed(CurrentSpeeed);
            Console.WriteLine("Car started. Speed is 0.");
        }

        public void Stop()
        {
            if (CurrentSpeeed == 0)
            {
                IsRunning = false;
                Console.WriteLine("Car stopped successfully.");
            }
            else
            {
                Console.WriteLine("Error: Speed must be 0 before stopping!");
            }
        }

        public void Accelerate()
        {
            if (!IsRunning) return;

            if (CurrentSpeeed + 20 <= 200)
            {
                CurrentSpeeed += 20;
                Console.WriteLine($"Accelerating... New Speed: {CurrentSpeeed} km/h");
                Engine.UpdateSpeed(CurrentSpeeed);
            }
        }

        public void Brake()
        {
            if (!IsRunning) return;

            if (CurrentSpeeed - 20 >= 0)
            {
                CurrentSpeeed -= 20;
                Console.WriteLine($"Braking... New Speed: {CurrentSpeeed} km/h");
                Engine.UpdateSpeed(CurrentSpeeed);
            }
        }
    }
}
