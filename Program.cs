using System;

namespace ArrayPratik
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Aşama: 10 adet tam sayı verisi alacak bir dizi tanımlayınız
            int[] sayilar = new int[10];
            
            Console.WriteLine("=== C# Array Pratik ===");
            Console.WriteLine();
            
            // 2. Aşama: Bu dizinin elemanlarını bir for döngüsü ile doldurup, foreach döngüsü ile tekrar ekrana yazınız
            Console.WriteLine("2. Aşama: Diziyi for döngüsü ile doldurma ve foreach ile yazdırma");
            Console.WriteLine("Dizi elemanları:");
            
            // For döngüsü ile diziyi doldurma
            for (int i = 0; i < sayilar.Length; i++)
            {
                sayilar[i] = (i + 1) * 5; // Örnek değerler: 5, 10, 15, 20, 25, 30, 35, 40, 45, 50
            }
            
            // Foreach döngüsü ile ekrana yazdırma
            foreach (int sayi in sayilar)
            {
                Console.Write(sayi + " ");
            }
            Console.WriteLine();
            Console.WriteLine();
            
            // 3. Aşama: Bu diziye kullanıcıdan alınan yeni bir değeri ekleyiniz (11. eleman olarak)
            Console.WriteLine("3. Aşama: Kullanıcıdan yeni değer alma ve 11. eleman olarak ekleme");
            Console.Write("Lütfen eklemek istediğiniz sayıyı girin: ");
            
            try
            {
                int yeniSayi = Convert.ToInt32(Console.ReadLine());
                
                // Diziyi genişletme (Array.Resize kullanarak)
                Array.Resize(ref sayilar, sayilar.Length + 1);
                sayilar[sayilar.Length - 1] = yeniSayi;
                
                Console.WriteLine($"Yeni sayı ({yeniSayi}) başarıyla eklendi!");
                Console.WriteLine("Güncellenmiş dizi:");
                foreach (int sayi in sayilar)
                {
                    Console.Write(sayi + " ");
                }
                Console.WriteLine();
                Console.WriteLine();
            }
            catch (FormatException)
            {
                Console.WriteLine("Hata: Geçerli bir sayı girmediniz!");
                return;
            }
            
            // 4. Aşama: Bu diziyi büyükten küçüğe ekrana yazdırınız
            Console.WriteLine("4. Aşama: Diziyi büyükten küçüğe sıralama");
            
            // Array.Sort ile küçükten büyüğe sıralama, sonra Array.Reverse ile ters çevirme
            Array.Sort(sayilar);
            Array.Reverse(sayilar);
            
            Console.WriteLine("Büyükten küçüğe sıralanmış dizi:");
            foreach (int sayi in sayilar)
            {
                Console.Write(sayi + " ");
            }
            Console.WriteLine();
            
            Console.WriteLine();
            Console.WriteLine("Program tamamlandı. Çıkmak için bir tuşa basın...");
            Console.ReadKey();
        }
    }
}
