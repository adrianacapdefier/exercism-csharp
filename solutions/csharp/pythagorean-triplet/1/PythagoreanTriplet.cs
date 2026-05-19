public static class PythagoreanTriplet
{
    public static IEnumerable<(int a, int b, int c)> TripletsWithSum(int sum)
    {
        for(int a=1; a<sum; a++){
            for(int b=a+1; b<sum; b++){
                int c=sum-a-b;
                if(a<b && b<c && IsPythagoreanTripletEqual(a,b,c))
                    yield return (a,b,c);
            }
        }
    }

    private static bool IsPythagoreanTripletEqual(int a, int b, int c)=>((Math.Pow(a,2)+Math.Pow(b,2))==Math.Pow(c,2));
}