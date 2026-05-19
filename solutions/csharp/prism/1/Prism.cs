public static class Prism
{
    public readonly record struct LaserInfo(double X, double Y, double Angle);

    public readonly record struct PrismInfo(int Id, double X, double Y, double Angle);

    public static int[] FindSequence(LaserInfo laser, PrismInfo[] prisms)
    {
        double curX=laser.X;
        double curY=laser.Y;
        double curAngle=laser.Angle;
        var hitAnglesIds=new List<int>();
        int maxHits = prisms.Length * 2;
        
        while(hitAnglesIds.Count < maxHits){

            PrismInfo? target = null;
            double minDistance = double.MaxValue;

            foreach (var p in prisms)
            {
                
                double dx = p.X - curX;
                double dy = p.Y - curY;
    
                if (Math.Abs(dx) < 0.001 && Math.Abs(dy) < 0.001) continue;
    
                double anglesPrism = Math.Atan2(dy, dx) * (180.0 / Math.PI);
                
                if (AreAnglesEq(curAngle, anglesPrism))
                {
                    double dist = Math.Sqrt(dx * dx + dy * dy);
                    if (dist < 0.0001) continue;
                    
                    if (dist < minDistance)
                    {
                        minDistance = dist;
                        target = p;
                    }
                }
            }
    
            if (target != null)
            {
                hitAnglesIds.Add(target.Value.Id);
                curX = target.Value.X;
                curY = target.Value.Y;
                curAngle += target.Value.Angle; 
            }
            else
            {
                break; 
            }
        }

        return hitAnglesIds.ToArray();
    }

    private static bool AreAnglesEq(double a1, double a2)
    {
        double mod1 = (a1 % 360 + 360) % 360;
        double mod2 = (a2 % 360 + 360) % 360;
        double diff = Math.Abs(mod1 - mod2);
    
        return diff < 0.1 || diff > 359.9;
    }
}
