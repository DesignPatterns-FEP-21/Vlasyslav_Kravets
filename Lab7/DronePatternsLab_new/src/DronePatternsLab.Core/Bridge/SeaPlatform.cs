using System;

namespace DronePatternsLab.Core.Bridge
{
    public class SeaPlatform : IMovementImplementor
    {
        public void TakeOff() => Console.WriteLine("SeaPlatform: (no takeoff) initializing surface systems");
        public void Land() => Console.WriteLine("SeaPlatform: Docking/Stopping");
        public void MoveTo((double Lat,double Lon) coord) => Console.WriteLine($"SeaPlatform: Cruising to {coord}");
        public void AdjustCourse((double dx,double dy) vector) => Console.WriteLine($"SeaPlatform: Adjusting rudder by {vector}");
        public void HoldPosition() => Console.WriteLine("SeaPlatform: Anchoring/holding position");
        public void SetMode(string mode) => Console.WriteLine($"SeaPlatform: Setting mode {mode}");
        public void Broadcast(string message) => Console.WriteLine($"SeaPlatform(Swarm): {message}");
    }
}
