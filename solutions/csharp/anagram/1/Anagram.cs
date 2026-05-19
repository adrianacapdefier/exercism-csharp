using System.Text;
using System.Linq;

public class Anagram
{
    private string _baseWord;
    private string _sortedWord;
    
    public Anagram(string baseWord)
    {
        _baseWord=baseWord.ToLower();
        _sortedWord=new string(_baseWord.OrderBy(c=>c).ToArray());
    }

    public string[] FindAnagrams(string[] potentialMatches)
    {
        List<string> foundAnagrams=new List<string>();
        
        foreach(var word in potentialMatches){
            
            var lowerWord=word.ToLower();
            var sortedWord=new string(lowerWord.OrderBy(c=>c).ToArray());
            
            if(lowerWord!=_baseWord && word.Length==_baseWord.Length){
                if(_sortedWord==sortedWord) {
                    foundAnagrams.Add(word);
                }
            }
        }
        return foundAnagrams.ToArray();
        
    }
}