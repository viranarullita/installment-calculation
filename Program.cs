using System;

namespace Angsuran
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Aplikasi Perhitungan Angsuran\n");

            // Input dari user
            Console.Write("Input OTR (contoh: 240000000) = ");
            double otr = Convert.ToDouble(Console.ReadLine());

            Console.Write("Input Persentase DP (tanpa tanda %, contoh: 20) = ");
            double dpPersen = Convert.ToDouble(Console.ReadLine());

            Console.Write("Input Jangka Waktu (tahun, contoh: 1,5) = ");
            double jangkaTahun = Convert.ToDouble(Console.ReadLine());

            int jangkaBulan = (int)(jangkaTahun * 12);
            double dp = otr * (dpPersen / 100);
            double pokokUtang = otr - dp;

            double bunga;
            if (jangkaBulan <= 12)
            {
                bunga = 0.12; 
            }
            else if (jangkaBulan > 12 && jangkaBulan <= 24)
            {
                bunga = 0.14; 
            }
            else
            {
                bunga = 0.165; 
            }

            double angsuranPerBulan = (pokokUtang + (pokokUtang * bunga)) / jangkaBulan;

            Console.WriteLine("\n=== Hasil Perhitungan ===");
            Console.WriteLine($"Harga Mobil (OTR)   : Rp {otr:N0}");
            Console.WriteLine($"Down Payment ({dpPersen}%)  : Rp {dp:N0}");
            Console.WriteLine($"Pokok Utang         : Rp {pokokUtang:N0}");
            Console.WriteLine($"Bunga               : {bunga * 100}%");
            Console.WriteLine($"Jangka Waktu        : {jangkaBulan} bulan");
            Console.WriteLine($"-----------------------------------");
            Console.WriteLine($"Angsuran Per Bulan  : Rp {angsuranPerBulan:N0}");

            Console.ReadKey();
        }
    }
}
