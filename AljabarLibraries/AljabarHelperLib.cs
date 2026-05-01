namespace AljabarLibraries
{
    public class AljabarHelperLib
    {
        public static double[] AkarPersamaanKuadrat(double[] persamaan)
        {
            if (persamaan == null || persamaan.Length < 3) 
            {
                throw new ArgumentException("Persamaan tidak boleh kosong dan harus sebanyak 3 bilangan");
            }

            double a = persamaan[0];
            double b = persamaan[1];
            double c = persamaan[2];

            if (a == 0)
            {
                throw new ArgumentException("Bilangan pertama tidak boleh nol");
            }

            double diskriminan = (b*b) - (4*a*c);

            double apk1 = (-b + Math.Sqrt(diskriminan)) / (2*a);
            double apk2 = (-b - Math.Sqrt(diskriminan)) / (2 * a);

            return new double[] { apk1, apk2 };
        }

        public static double[] HasilKuadrat(double[] persamaan) 
        {
            if (persamaan == null || persamaan.Length < 2)
            {
                throw new ArgumentException("Persamaan tidak boleh kosong dan harus sebanyak 2 bilangan");
            }

            double a = persamaan[0];
            double b = persamaan[1];

            double awal = a*a;
            double tengah = 2*a*b;
            double akhir = b*b;

            return new double[] { awal, tengah, akhir };
        }
    }
}
