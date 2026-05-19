using System.Numerics;

public static class DiffieHellman
{
    
    public static BigInteger PrivateKey(BigInteger primeP) 
    {
        Random rnd=new Random();
        byte[] data=primeP.ToByteArray();
        BigInteger a;

        do{
            rnd.NextBytes(data);
            a=new BigInteger(data);
            if(a<0) a=-a;
        }while(a<=1 || a>=primeP);

        return a;
    }

    public static BigInteger PublicKey(BigInteger primeP, BigInteger primeG, BigInteger privateKey)=>BigInteger.ModPow(primeG,privateKey, primeP);
    
    public static BigInteger Secret(BigInteger primeP, BigInteger publicKey, BigInteger privateKey)=>BigInteger.ModPow(publicKey,privateKey, primeP);
}