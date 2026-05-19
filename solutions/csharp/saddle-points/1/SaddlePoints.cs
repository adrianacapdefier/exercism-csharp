public static class SaddlePoints
{
    public static IEnumerable<(int, int)> Calculate(int[,] matrix)
    {
        List<int> maxValuesPerRow=new List<int>();
        List<int> minValuesPerCol=new List<int>();
        
        for(int i=0; i<matrix.GetLength(0); i++){
             int max=matrix[i,0];
              for(int j=1; j<matrix.GetLength(1); j++){
                  if(matrix[i,j]>max)
                      max=matrix[i,j];
              }
            maxValuesPerRow.Add(max);
        }
        
        for(int j=0; j<matrix.GetLength(1); j++){
            int min=matrix[0,j];
              for(int i=1; i<matrix.GetLength(0); i++){
                  if(matrix[i,j]<min)
                      min=matrix[i,j];
              }
            minValuesPerCol.Add(min);
        }

        for(int i=0; i<matrix.GetLength(0); i++){
            for(int j=0; j<matrix.GetLength(1); j++){
                if(matrix[i,j]==maxValuesPerRow[i] && matrix[i,j]==minValuesPerCol[j])
                        yield return (i+1,j+1);
            }
        }
    }
}
