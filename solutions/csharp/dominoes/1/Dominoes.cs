public static class Dominoes
{
    public static bool CanChain(IEnumerable<(int, int)> dominoes)
    {
        var dominoesToList=dominoes.ToList();
        if(dominoesToList.Count==0) return true;

        if (dominoesToList.Count == 1) return dominoesToList[0].Item1 == dominoesToList[0].Item2;

        bool[] used=new bool[dominoesToList.Count];
        
        return IsMatch(dominoesToList[0].Item1,dominoesToList[0].Item1,dominoesToList, used,0);
        
    }

       public static bool IsMatch(int firstNumberInList, int lastNumberInList, List<(int, int)> dominoes, bool[] used, int countAll)
       {
           if(countAll==dominoes.Count()) return firstNumberInList==lastNumberInList;
           
           for(int i=0; i<dominoes.Count; i++)
           {
               if(!used[i])
               {
                   var domino=dominoes[i];
                   int lastNumberInListCopy=-1;
                   
                   if(domino.Item1==lastNumberInList)
                       lastNumberInListCopy=domino.Item2;
                   else if(domino.Item2==lastNumberInList)
                       lastNumberInListCopy=domino.Item1;

                   if(lastNumberInListCopy!=-1)
                   {
                       used[i]=true;
                       if(IsMatch(firstNumberInList,lastNumberInListCopy,dominoes,used,countAll+ 1)) 
                           return true;
                       else
                           used[i]=false;
                       
                   }
                   
               }
           }
           
           return false;
       }
    
}