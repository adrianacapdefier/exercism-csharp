public static class LogAnalysis 
{
    
    public static string SubstringAfter(this string input, string delimiter){
        
        if(string.IsNullOrEmpty(input)) return "The input is empty!";

        int index=input.IndexOf(delimiter); //the start of the delimiter
        int startIndex=index+delimiter.Length; //the length of the delimiter

        return input.Substring(startIndex); //the cutting starts after the delimiter
    }

    public static string SubstringBetween(this string input, string start, string end){
         if(string.IsNullOrEmpty(input)) return "The input is empty!";

         int delimiterStart=input.IndexOf(start)+start.Length; 
         int delimiterEnd=input.IndexOf(end);

        return input.Substring(delimiterStart, delimiterEnd-delimiterStart); 
    }
    
    public static string Message(this string log) => log.SubstringAfter(": ");

    public static string LogLevel(this string log) => log.SubstringBetween("[", "]");

    
}