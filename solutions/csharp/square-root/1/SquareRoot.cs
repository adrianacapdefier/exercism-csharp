public static class SquareRoot
{
    public static int Root(int number)
    {
        if(number<2) return number;
        
        int start=1, end=number, result=0;

        while(start<=end)
        {
            int middle=(start+end)/2;
            if(middle*middle<=number){
                result=middle;
                start=middle+1;
            }
            else
                end=middle-1;
        }
        
        return result;
    }
}
