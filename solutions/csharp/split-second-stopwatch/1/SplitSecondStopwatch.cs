public enum StopwatchState
{
    Ready,
    Running,
    Stopped
}

public class SplitSecondStopwatch(TimeProvider time)
{    
    public StopwatchState State { get; private set; } = StopwatchState.Ready;

    private DateTimeOffset _start;
    private TimeSpan _currentLapStopped;
    private TimeSpan _lapsSum;
    
    public TimeSpan CurrentLap => State == StopwatchState.Running 
        ? _currentLapStopped + (time.GetUtcNow() - _start) 
        : _currentLapStopped;
    
    public TimeSpan Total => State == StopwatchState.Running 
        ? _lapsSum + (time.GetUtcNow() - _start) 
        : _lapsSum;

    private readonly List<TimeSpan> _laps=new List<TimeSpan>();
    public IReadOnlyCollection<TimeSpan> PreviousLaps => _laps;
    
   

    public void Start()
    {
        if (State == StopwatchState.Running)
            throw new InvalidOperationException();
        
        State=StopwatchState.Running;
        _start=time.GetUtcNow();
        
    }

    public void Stop()
    {
        if (State != StopwatchState.Running)
            throw new InvalidOperationException();
        
        DateTimeOffset now=time.GetUtcNow();
        TimeSpan lastLap=now-_start;

        _currentLapStopped += lastLap;
        _lapsSum += lastLap;
        
        State=StopwatchState.Stopped;
    }

    public void Reset()
    {
        if (State != StopwatchState.Stopped)
            throw new InvalidOperationException();

        _laps.Clear();
        
        _lapsSum = TimeSpan.Zero;
        _currentLapStopped = TimeSpan.Zero;
        State = StopwatchState.Ready;
    }

    public void Lap()
    {
        if (State != StopwatchState.Running)
            throw new InvalidOperationException();
        
        DateTimeOffset now=time.GetUtcNow();
        TimeSpan lapDuration=_currentLapStopped+(now-_start);

        _laps.Add(lapDuration);

        _lapsSum += (now - _start);;
        _start=now;
        _currentLapStopped = TimeSpan.Zero;
        
    }
}
