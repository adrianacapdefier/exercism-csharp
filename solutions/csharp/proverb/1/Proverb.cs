public static class Proverb
{
    public static string[] Recite(string[] subjects)
    {
       if (subjects.Length == 0) return new string[0];
        
       string[] proverbs=new string[subjects.Length];
        
       for(int i=0; i<subjects.Length-1; i++){
           proverbs[i] = $"For want of a {subjects[i]} the {subjects[i + 1]} was lost.";
       }
        
       proverbs[subjects.Length-1]=$"And all for the want of a {subjects[0]}.";

       return proverbs;
    }
}