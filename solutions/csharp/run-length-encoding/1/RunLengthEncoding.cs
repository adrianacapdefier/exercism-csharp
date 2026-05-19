using System.Text;

public static class RunLengthEncoding
{
    public static string Encode(string input){

        StringBuilder numberOfLetters=new StringBuilder();
        int count=1;
        for(int i=0; i<input.Length; i++){
            if(i+1<input.Length && input[i]==input[i+1]){ 
                count++;
            }else{
                if(count>1){ numberOfLetters.Append(count);}
                numberOfLetters.Append(input[i]);
                count=1;
            }
        }

        return numberOfLetters.ToString();

        
    }

    public static string Decode(string input)
    {
        StringBuilder decoding=new StringBuilder();
        string digits="";
        
        foreach(var ch in input){
            if(char.IsDigit(ch)){
                digits+=ch;
            }
            else{

                int count;
                if(!string.IsNullOrEmpty(digits)){
                    count=int.Parse(digits);
                }else{
                    count=1;
                }
                
                for(int i=0; i<count; i++){
                    decoding.Append(ch);
                }
                digits="";
            }
            
        }

       

        return decoding.ToString();

    }
}
