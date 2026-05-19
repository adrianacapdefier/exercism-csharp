public static class LineUp
{
    public static string Format(string name, int number)
    {
       if(string.IsNullOrEmpty(name) || number<1 || number>999) return "Sorry, we are out of numbers!";

        string suffix;

        if(number%100>=11 && number%100<=13) suffix="th";
        else{
            if(number%10==1) {suffix="st";}
            else if(number%10==2) {suffix="nd";}
            else if(number%10==3) {suffix="rd";}
            else {suffix="th";}
        }
        

       return $"{name}, you are the {number}{suffix} customer we serve today. Thank you!";
        
    }
}
