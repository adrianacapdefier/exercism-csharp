public static class ResistorColorDuo
{
    public static int Value(string[] colors)
    {
       Dictionary<string, int> resistorsColor=new Dictionary<string, int>{
           {"black",0},
           {"brown",1},
           {"red",2},
           {"orange",3},
           {"yellow",4},
           {"green",5},
           {"blue",6},
           {"violet",7},
           {"grey",8},
           {"white",9}
       };

        string result=$"{resistorsColor[colors[0]]}{resistorsColor[colors[1]]}";
        
        return Int32.Parse(result);

   
        
        
    }
}
