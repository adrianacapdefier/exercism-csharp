using System.Linq;

public static class DifferenceOfSquares
{
    public static int CalculateSquareOfSum(int max){
        
        var range=Enumerable.Range(1,max);
        int sum=range.Sum();
        return sum*sum;
    }

    public static int CalculateSumOfSquares(int max)
    {   
        var range=Enumerable.Range(1,max);
        return range.Select(x=>x*x).Sum();
        
    }

    public static int CalculateDifferenceOfSquares(int max)=>CalculateSquareOfSum(max)-CalculateSumOfSquares(max);
}