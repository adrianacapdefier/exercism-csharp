public class SpaceAge
{
    private int _seconds;
    public SpaceAge(int seconds)
    {
        _seconds=seconds;
    }

    private double EarthYears() => _seconds / 31557600.0;

    public double OnEarth()=>Math.Round(EarthYears(),2);

    public double OnMercury()=>Math.Round(EarthYears()/0.2408467,2);

    public double OnVenus()=>(EarthYears()/0.61519726);

    public double OnMars()=>Math.Round(EarthYears()/1.8808158,2);

    public double OnJupiter()=>Math.Round(EarthYears()/11.862615,2);

    public double OnSaturn()=>Math.Round(EarthYears()/29.447498,2);

    public double OnUranus()=>Math.Round(EarthYears()/84.016846,2);

    public double OnNeptune()=>Math.Round(EarthYears()/164.79132,2);
}