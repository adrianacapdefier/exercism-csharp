class RemoteControlCar
{
    private int _speed;
    private int _battery;
    private int _batteryDrain;
    private int _distanceDriven;
    
    public RemoteControlCar(int speed, int batteryDrain){
        _speed=speed;
        _battery=100;
        _batteryDrain=batteryDrain;
        _distanceDriven=0;
    }

    public int GetSpeed()=>_speed;
    public int GetBatteryDrained()=>_batteryDrain;

    public bool BatteryDrained() => (_battery<_batteryDrain);

    public int DistanceDriven() => _distanceDriven;
    

    public void Drive()
    {
        if (!BatteryDrained()) {
            _distanceDriven += _speed;
            _battery -= _batteryDrain; 
        }
        
    }

    public static RemoteControlCar Nitro()=> new RemoteControlCar(50,4);
}

class RaceTrack
{
    private int _distance;

    public RaceTrack(int distance){
        _distance=distance;
    }

    public bool TryFinishTrack(RemoteControlCar car) {

        int numberOfDrives=100/car.GetBatteryDrained();
        int maxDistance=numberOfDrives*car.GetSpeed();

        return maxDistance >=_distance;
    }
}
