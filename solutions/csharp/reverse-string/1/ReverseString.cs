using System.Text;

public static class ReverseString
{
    public static string Reverse(string input)
    {
        StringBuilder reverse=new StringBuilder();

        for(int i=input.Length-1; i>=0; i--){
            reverse.Append(input[i]);
        }

        return reverse.ToString();
    }
}