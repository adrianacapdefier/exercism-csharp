public static class PhoneNumber
{
    public static (bool IsNewYork, bool IsFake, string LocalNumber) Analyze(string phoneNumber)
    {
        string delimiter="-";
        int index=phoneNumber.IndexOf(delimiter);
        
        var areaCode=phoneNumber.Substring(0,index).ToString();
        var preffix=phoneNumber.Substring(index+1,3).ToString();
        string local=phoneNumber.Substring(phoneNumber.LastIndexOf("-")+1).ToString();

        if(areaCode=="000" || preffix=="000" || local=="0000") return (false, true, "0000");

        bool isFk=false;
        if(preffix == "555") isFk=true;

        List<string> newYorkCodes=new List<string>{"212", "718", "917", "646", "347", "332", "929", "917","465"};
        bool isNy=newYorkCodes.Contains(areaCode);

        return (isNy, isFk, local);
        
    }

    public static bool IsFake((bool IsNewYork, bool IsFake, string LocalNumber) phoneNumberInfo) => (phoneNumberInfo.IsFake);
}
