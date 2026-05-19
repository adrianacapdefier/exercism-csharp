public static class Knapsack
{
    public static int MaximumValue(int maximumWeight, (int weight, int value)[] items)
    { 
        var maxValues=new List<(int weightSum, int valueSum)>();
        maxValues.Add((0,0));

      
        foreach(var item in items){ 
            
            int limit = maxValues.Count;
            
            for(int i=0; i<limit; i++){
           
                int weightSumNew=maxValues[i].weightSum+item.weight;
                int valueSumNew=maxValues[i].valueSum+item.value;
    
                if(weightSumNew<=maximumWeight)
                    maxValues.Add((weightSumNew, valueSumNew));
            
             }
        }

       int max=0;
    
       foreach(var item in maxValues){
           if(item.valueSum>max)
               max=item.valueSum;
       }
        
       return max;

    }
}
