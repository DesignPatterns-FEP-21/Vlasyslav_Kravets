using System;

namespace DronePatternsLab.Core.Bridge
{
    public class SurfacePlatform : IMovementImplementor
    {
        public void TakeOff() => Console.WriteLine("SurfacePlatform: Powering motors");
        public void Land() => Console.WriteLine("SurfacePlatform: Stopping motors");
        public void MoveTo((double Lat,double Lon) coord) => Console.WriteLine($"SurfacePlatform: Driving to {coord}");
        public void AdjustCourse((double dx,double dy) vector) => Console.WriteLine($"SurfacePlatform: Adjusting steering by {vector}");
        public void HoldPosition() => Console.WriteLine("SurfacePlatform: Stopping and holding");
        public void SetMode(string mode) => Console.WriteLine($"SurfacePlatform: Setting mode {mode}");
        public void Broadcast(string message) => Console.WriteLine($"SurfacePlatform(Swarm): {message}");
    }
}
