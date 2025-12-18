using System;

namespace DronePatternsLab.Core.Bridge
{
    public class DroneController
    {
        private readonly IMovementImplementor _impl;

        public DroneController(IMovementImplementor impl) => _impl = impl;

        public void GoTo((double Lat, double Lon) coord, int retries = 3)
        {
            int attempt = 0;
            while (attempt++ < retries)
            {
                try
                {
                    _impl.MoveTo(coord);
                    return;
                }
                catch
                {
                    if (attempt >= retries) throw;
                }
            }
        }

        public void AdjustCourse((double dx, double dy) vector) => _impl.AdjustCourse(vector);
        public void SetSwarm() => _impl.SetMode("swarm");
        public void SetSingle() => _impl.SetMode("single");
        public void TakeOff() => _impl.TakeOff();
        public void Land() => _impl.Land();

        public void Broadcast(string message) => _impl.Broadcast(message);
    }
}
