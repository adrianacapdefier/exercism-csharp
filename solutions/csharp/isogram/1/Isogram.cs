using System.Linq;

public static class Isogram
{
    public static bool IsIsogram(string word){
        
        var onlyLetters=word.ToLower().Where(char.IsLetter).ToList();
        return onlyLetters.Distinct().Count()==onlyLetters.Count();
    }
}
