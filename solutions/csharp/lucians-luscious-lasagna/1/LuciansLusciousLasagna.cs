class Lasagna
{
    // TODO: define the 'ExpectedMinutesInOven()' method
    public int ExpectedMinutesInOven(){
        return 40;
    }

    // TODO: define the 'RemainingMinutesInOven()' method

    public int RemainingMinutesInOven(int actualMinutesInOven){
        int expectedMinutesInOven=ExpectedMinutesInOven();

        if (actualMinutesInOven<0) {    
            Console.WriteLine("The dinner has to stay in oven more than 1 minute!");
        }else if (actualMinutesInOven > 40){
             Console.WriteLine("The dinner stayed too long in the oven! It might be burned");
        }
        
        int minutesStillInOven=expectedMinutesInOven-actualMinutesInOven;

        return minutesStillInOven;   
    }

    // TODO: define the 'PreparationTimeInMinutes()' method

    public int PreparationTimeInMinutes(int numbersOfLayers){
        int minutesSpentPreparing=numbersOfLayers*2;

        return minutesSpentPreparing;
    }

    // TODO: define the 'ElapsedTimeInMinutes()' method

    public int ElapsedTimeInMinutes(int numbersOfLayers, int actualMinutesInOven){
        
        int preparationTimeInMinutes=PreparationTimeInMinutes(numbersOfLayers);
        int minCookingLasagna=preparationTimeInMinutes+actualMinutesInOven;

        return minCookingLasagna;
    }
    
}
