using System.Linq;

public static class ProteinTranslation
{
    public static string[] Proteins(string strand)
    {
        string[] codons=strand.Chunk(3).Select(c=>new string(c)).ToArray();
        List<string> proteins=new List<string>();

        int index=0;

        while(index<codons.Length)
        {

            string codon=codons[index];
            string protein="";
            
            switch(codon){
                case "AUG":protein="Methionine"; break;
                case "UUU":
                case "UUC":protein="Phenylalanine"; break;
                case "UUA":
                case "UUG":protein="Leucine"; break;
                case "UCU":
                case "UCC":
                case "UCA":
                case "UCG":protein="Serine"; break;
                case "UAU":
                case "UAC":protein="Tyrosine"; break;
                case "UGU":
                case "UGC":protein="Cysteine"; break;
                case "UGG":protein="Tryptophan"; break;
                default:protein="STOP"; break; 
            }
            
            if(protein=="STOP")
                   break;
            
             proteins.Add(protein);
            
            index++;
        }

        return proteins.ToArray();
            
    }
}