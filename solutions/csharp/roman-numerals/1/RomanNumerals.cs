using System.Text;

public static class RomanNumeralExtension
{
    public static string ToRoman(this int value)
    {
        if(value==0) return "Nulla";

     List<(string Symbol, int Value)> romanPairs = new List<(string Symbol, int Value)>
        {
            ("M", 1000),
            ("CM", 900),
            ("D", 500),
            ("CD", 400),
            ("C", 100),
            ("XC", 90),
            ("L", 50),
            ("XL", 40),
            ("X", 10),
            ("IX", 9),
            ("V", 5),
            ("IV", 4),
            ("I", 1)
        };

        StringBuilder roman=new StringBuilder();

        foreach(var pair in romanPairs){
            while(value>=pair.Value){
                roman.Append(pair.Symbol);
                value-=pair.Value;
            }
        }    

        return roman.ToString();
    }
}