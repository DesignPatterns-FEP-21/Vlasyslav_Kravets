using System;

namespace DronePatternsLab.Core.Bridge
{
    public class AirPlatform : IMovementImplementor
    {
        public void TakeOff() => Console.WriteLine("AirPlatform: Taking off");
        public void Land() => Console.WriteLine("AirPlatform: Landing");
        public void MoveTo((double Lat,double Lon) coord) => Console.WriteLine($"AirPlatform: Moving to {coord}");
        public void AdjustCourse((double dx,double dy) vector) => Console.WriteLine($"AirPlatform: Adjusting course {vector}");
        public void HoldPosition() => Console.WriteLine("AirPlatform: Holding position");
        public void SetMode(string mode) => Console.WriteLine($"AirPlatform: Setting mode {mode}");
        public void Broadcast(string message) => Console.WriteLine($"AirPlatform(Swarm): {message}");
    }
}
