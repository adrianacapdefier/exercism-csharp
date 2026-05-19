public class Robot
{
    private static readonly HashSet<string> ExistingNames = new HashSet<string>();
    private static readonly Random _random = new Random();

    private string _name;
    
    public string Name
    {
        get
        {
            if(string.IsNullOrEmpty(_name))
                _name=GenerateUniqueNames();
            return _name;
        }
    }

    public void Reset()
    {
         if(!string.IsNullOrEmpty(_name)){
             ExistingNames.Remove(_name);
             _name=null;
         }
    }

    public static string GenerateUniqueNames(){

        string newName;

        do{
            newName=GenerateRandomNames();
        }while(ExistingNames.Contains(newName));

        ExistingNames.Add(newName);
        return newName;
    }

    public static string GenerateRandomNames(){

        char c1=(char)_random.Next('A','Z'+1); //in ASCII, A=65 and Z=90 +1=91, random between 65-91
        char c2=(char)_random.Next('A','Z'+1);

        int digits=_random.Next(0,1000);

        return $"{c1}{c2}{digits:D3}";
    }
}