public static class Bob
{
    public static string Response(string statement)
    {
        string cleanedStatement=statement.Trim();
        if(string.IsNullOrEmpty(cleanedStatement)) return "Fine. Be that way!";
        
        bool isQuestion=cleanedStatement[cleanedStatement.Length-1]=='?';
        bool isShouting = (cleanedStatement == cleanedStatement.ToUpper()) && cleanedStatement.Any(char.IsLetter);

        if (isQuestion && isShouting) return "Calm down, I know what I'm doing!";
        if(isQuestion) return "Sure.";
        if (isShouting) return "Whoa, chill out!";
        
        
        return "Whatever.";
       
    }
}