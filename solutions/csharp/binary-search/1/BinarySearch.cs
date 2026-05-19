public static class BinarySearch
{
    public static int Find(int[] input, int value)
    {
        for(int i=0; i<input.Length-1; i++){
            for(int j=0; j<input.Length-1-i; j++){
                if(input[j+1]<input[j]){
                    int temp=input[j];
                    input[j]=input[j+1];
                    input[j+1]=temp;
                }
            }
        }

        int start=0, end=input.Length-1, result=0;

        while(start<=end){

            int middle=(start+end)/2;

            if(input[middle]==value) return middle;
                
            if(input[middle]<=value)
                start=middle+1;
            else
                end=middle-1;

        }

        return -1;
    }
}