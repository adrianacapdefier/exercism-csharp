using System.Text;
using System.Text.RegularExpressions;

public static class Acronym
{
    public static string Abbreviate(string phrase){

        StringBuilder acronym=new StringBuilder();
        
        if(string.IsNullOrEmpty(phrase)) return "The phrase is empty";
        
        string[] separator=Regex.Split(phrase, @"[^a-zA-Z']+");

        foreach(var word in separator){

            acronym.Append(char.ToUpper(word[0]));
        }

        return acronym.ToString();
    }
}