namespace Matrici_5_pt2
{
    internal class Program
    {
        static void somma(int[,] matrice1, int[,] matrice2)
        {
            int sommaM = 0;
            int[] vc = new int[matrice1.GetLength(1)];
            int[] vr = new int[matrice1.GetLength(0)];
            for (int i = 0; i < matrice1.GetLength(0); i++)
            {
                for (int j = 0; j < matrice1.GetLength(1); j++)
                {
                    matrice2[i,j] = sommaM - vc[j] - vr[i] + matrice1[i,j];
                    Console.Write(matrice2[i,j]+" ");
                }
                Console.WriteLine();
            }
            
        }
        static int[] generaVRiga(int[,] matrice)
        {
            int[] vr=new int[matrice.GetLength(0)];
            for(int i = 0; i < matrice.GetLength(0); i++)
            {
                for(int j = 0;j < matrice.GetLength(1); j++)
                {
                    vr[i] += matrice[i,j];
                }
            }
            return vr;
        }
        static int[] generaVColonna(int[,] matrice)
        {
            int[] vc = new int[matrice.GetLength(1)];
            for (int i = 0; i < matrice.GetLength(0); i++)
            {
                for( int j = 0;j<matrice.GetLength(1); j++)
                {
                    vc[j] += matrice[i,j];
                }
            }
            return vc;
        }
        static void stampa(int[,] matrice1)
        {
            for (int i = 0; i < matrice1.GetLength(0); i++)
            {
                for (int j = 0; j < matrice1.GetLength(1); j++)
                {
                    Console.Write($"[{matrice1[i, j]}]");
                }
                Console.WriteLine();
            }
        }

        static void Main(string[] args)
        {
            int[,] matrice1 = { { 1, 2, 3, 4 }, { 5, 6, 7, 8 }, { 9, 10, 11, 12 }, { 13, 14, 15, 16 } };
            int[,] matrice2 = new int[4, 4];
            int[] vr = new int[matrice1.GetLength(0)];
            int[] vc = new int[matrice1.GetLength(1)];
            stampa(matrice1);
            somma(matrice1 , matrice2);
            generaVRiga(matrice1 );
            generaVColonna(matrice1 );
        }
    }
}    
    

