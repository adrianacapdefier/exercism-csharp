using System.Text;

public static class RotationalCipher
{
    public static string Rotate(string text, int shiftKey)
    {
        StringBuilder caesarCipher = new StringBuilder();
        
        foreach(var character in text){

            char baseChar=char.IsUpper(character) ? 'A':'a';
            
            if(char.IsLetter(character)){
                caesarCipher.Append((char)((((character-baseChar)+shiftKey)%26)+baseChar)); 
            }
            else{
                 caesarCipher.Append(character);
            }
        }

        return caesarCipher.ToString();

        
    }
}