public class SpiralMatrix
{
    public static int[,] GetMatrix(int size)
    {
       int[,] matrix=new int[size, size];

       int top=0, down=size-1;
       int left=0, right=size-1;
       

       int startValue=1;
        
       while(startValue<=size*size){
           for(int i=left; i<=right; i++){
               matrix[top, i]=startValue++;
           }
           top++;

           for(int i=top; i<=down; i++){
               matrix[i, right]=startValue++;
           }
           right--;

           for(int i=right; i>=left; i--){
               matrix[down, i]=startValue++;
           }
           down--;

           for(int i=down; i>=top; i--){
               matrix[i, left]=startValue++;
           }
           left++;
       }

       return matrix;
    }
}
