public static class BookStore
{
    public static decimal Total(IEnumerable<int> books)
    {
        var booksList=books.ToList();
        var booksCopy=new Dictionary<int, int>();
        
       foreach(var book in books){
           if(booksCopy.ContainsKey(book))
               booksCopy[book]++;
           else
                booksCopy[book]=1;
       }

       var sets=new List<int>();
       var keys=booksCopy.Keys.ToList();
        
       bool stillHasBooks=true;
        
       while(stillHasBooks){
           int size=0;
           stillHasBooks=false;

           foreach(var key in keys){
               if(booksCopy[key]>0){
                   size++;
                   booksCopy[key]--;
                   stillHasBooks=true;
                   
               }
           }
           
           sets.Add(size);
       }

        while (sets.Contains(5) && sets.Contains(3)) {
            sets.Remove(5);
            sets.Remove(3);
            sets.Add(4);
            sets.Add(4);
        }

        decimal initialPrice=8.0m;
        decimal finalPrice=0.0m;

        foreach(var set in sets){
            if(set==1)
                finalPrice+=8.0m;
            else if(set==2)
                finalPrice+=set*(0.95m*initialPrice); //5% discount
            else if(set==3)
                finalPrice+=set*(0.9m*initialPrice);
            else if(set==4)
                finalPrice+=set*(0.8m*initialPrice);
            else if(set==4)
                finalPrice+=set*(0.9m*initialPrice+initialPrice);
            else if(set==5)
                finalPrice+=set*(0.75m*initialPrice);
        }
        
        return finalPrice;

        
        
    }
}