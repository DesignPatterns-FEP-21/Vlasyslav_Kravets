namespace DronePatternsLab.Core.Bridge
{
    public interface IMovementImplementor
    {
        void TakeOff();
        void Land();
        void MoveTo((double Lat,double Lon) coord);
        void AdjustCourse((double dx,double dy) vector);
        void HoldPosition();
        void SetMode(string mode);
        void Broadcast(string message);
    }
}
