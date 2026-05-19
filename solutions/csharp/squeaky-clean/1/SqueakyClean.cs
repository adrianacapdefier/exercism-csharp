using System.Text;

public static class Identifier
{
    public static string Clean(string identifier)
    {
        StringBuilder builder=new StringBuilder();
        bool upperNext=false;

        foreach(char character in identifier){
            
            if(character == ' '){ 
                builder.Append('_');
            } else if(char.IsControl(character)){
                builder.Append("CTRL");
            }else if(character=='-'){ 
                upperNext=true;
            }else if(upperNext){
                builder.Append(char.ToUpper(character));
                upperNext=false;
            }else if(char.IsLetter(character)){

                if (character >= '\u03B1' && character <= '\u03C9'){
                      
                } else{
                    builder.Append(character);
                }
            }
            
        }

        return builder.ToString();
    }
}
