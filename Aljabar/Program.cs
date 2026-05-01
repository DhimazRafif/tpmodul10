using AljabarLibraries;

class Program
{
    public static void Main(string[] args)
    {
        
        double[] input1 = {1,-3,-10};
        double[] input2 = {2,-3};

        double[] hasilAKP = AljabarHelperLib.AkarPersamaanKuadrat(input1);
        double[] hasilHK = AljabarHelperLib.HasilKuadrat(input2);

        Console.WriteLine($"Hasil Akar Persamaan Kuadrat untuk {input1[0]} , {input1[1]}, {input1[2]} adalah :");
        Console.WriteLine($"Output : ({hasilAKP[0]} , {hasilAKP[1]})");

        Console.WriteLine($"Hasil Kuadrat untuk {input2[0]} , {input2[1]} adalah : ");
        Console.WriteLine($"Output : ({hasilHK[0]} , {hasilHK[1]}, {hasilHK[2]})");
    }
}
