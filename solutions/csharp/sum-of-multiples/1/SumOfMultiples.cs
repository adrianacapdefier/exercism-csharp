public static class SumOfMultiples
{
    public static int Sum(IEnumerable<int> multiples, int max)
    {     
        List<int> uniqueMultiples=new List<int>();
        
        for(int i=1; i<max; i++){
            foreach(var multiple in multiples){
                if(multiple!=0 && i%multiple==0){
                    uniqueMultiples.Add(i);
                }
            }
        }

        int sum=0;
        var result=uniqueMultiples.Distinct();
        
        foreach(var multiple in result){
            sum+=multiple;
        }

        return sum;
    }
}