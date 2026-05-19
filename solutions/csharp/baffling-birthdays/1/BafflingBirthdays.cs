public static class BafflingBirthdays
{
    public static DateOnly[] RandomBirthdates(int numberOfBirthdays)
    {
        DateOnly[] birthdays=new DateOnly[numberOfBirthdays];
        DateOnly startDate=new DateOnly(2026,1,1);
        
        for(int i=0; i<numberOfBirthdays;i++){
             int randomBirthdate=Random.Shared.Next(0,365);
             birthdays[i]=startDate.AddDays(randomBirthdate);
        }

        return birthdays;
    }
    

    public static bool SharedBirthday(DateOnly[] birthdays){

        for(int i=0; i<birthdays.Length; i++){
             for(int j=i+1; j<birthdays.Length; j++){
                 if(birthdays[i].Month==birthdays[j].Month && birthdays[i].Day==birthdays[j].Day)
                     return true;
             }
        }
        return false;
    }
    
    public static double EstimatedProbabilityOfSharedBirthday(int numberOfBirthdays){

        if(numberOfBirthdays>365) return 1.0;

        double allDifferent=1.0;

        for(int i=0; i<numberOfBirthdays; i++){
            allDifferent*=(365.0-i)/365.0;
        }

        return (1.0-allDifferent)*100;
    }
}
