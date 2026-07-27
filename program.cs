using System.ComponentModel.Design;

namespace Hesap_Makinesi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("-------------------------------");
                Console.WriteLine("1 - Toplama                   |");
                Console.WriteLine("2 - Çıkarma                   |");
                Console.WriteLine("3 - Çarpma                    |");
                Console.WriteLine("4 - Bölme                     |");
                Console.WriteLine("5 - Üs alma                   |");
                Console.WriteLine("6 - Karekök alma              |");
                Console.WriteLine("7 - Daierenin alanı hesaplama |");
                Console.WriteLine("8 - Üçgenin alanı hesaplama   |");
                Console.WriteLine("0 - Çıkış                     |");
                Console.WriteLine("-------------------------------");
                Console.Write("Yapmak istediğiniz işlemi seçim: ");

                string seçim = Console.ReadLine();

                if (seçim == "0")
                {
                    Console.WriteLine("Çıkış Yapılıyor");
                    break;
                }

                if (seçim == "6")
                {
                    Console.Write("Karekökü alınacak sayıyı girin: ");
                    double sayi = Convert.ToDouble(Console.ReadLine());

                    Console.Write("kök derecesini giriniz (karekök için 2, küpkök için 3):");
                    double derece = Convert.ToDouble(Console.ReadLine());

                    if (derece == 0)
                    {
                        Console.WriteLine("Hata: Kök derecesi 0 olamaz");
                    }
                    else if (sayi < 0)
                    {
                        Console.WriteLine("Hata: karmaşık sayılarla karşılaşmamak için kök içi negatif girilemez");

                    }
                    else
                    {
                        double sonuç = Math.Pow(sayi, 1.0 / derece);
                        Console.WriteLine("Sonuç: " + sonuç);
                    }
                }

                else if (seçim == "7")
                {
                    Console.Write("Dairenin yarıçapını giriniz: ");
                    double yariCap = Convert.ToDouble(Console.ReadLine());

                    if (yariCap < 0)
                    {
                        Console.WriteLine("Hata: Yarıçap negatif bir değer olamaz");
                    }

                    else
                    {
                        double alan = Math.PI * Math.Pow(yariCap, 2);
                        Console.WriteLine("Dairenin Alanı: " + alan);
                    }
                }
                else if (seçim == "8")
                {
                    Console.Write("Üçgenin taban uzunluğunu giriniz: ");
                    double taban = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Üçgenin yüksekliğini giriniz");
                    double yükseklik = Convert.ToDouble(Console.ReadLine());

                    if (taban < 0 || yükseklik < 0)
                    {
                        Console.WriteLine("Hata: Uzunluk değerleri negatif olamaz");
                    }
                    else
                    {
                        double alan = (taban * yükseklik) / 2;
                        Console.WriteLine("üçgenin Alanı: " + alan);

                    }
                }
                else if (seçim == "1" || seçim == "2" || seçim == "3" || seçim == "4" || seçim == "5")
                {
                    Console.Write("1. Sayıyı girin : ");
                    double sayi1 = Convert.ToDouble(Console.ReadLine());

                    Console.Write("2. Sayıyı girin :");
                    double sayi2 = Convert.ToDouble(Console.ReadLine());

                    switch (seçim)
                    {
                        case "1":
                            Console.WriteLine("Sonuç: " + (sayi1 + sayi2));
                            break;

                        case "2":
                            Console.WriteLine("Sonuç: " + (sayi1 - sayi2));
                            break;

                        case "3":
                            Console.WriteLine("Sonuç: " + (sayi1 * sayi2));
                            break;

                        case "4":
                            if (sayi2 == 0)
                            {
                                Console.WriteLine("HATA: Hiçbir sayı sıfıra bölünemez");
                            }
                            else
                            {
                                Console.WriteLine("Sonuç: " + (sayi1 / sayi2));
                            }
                            break;
                        case "5":
                            Console.WriteLine("Sonuç:" + Math.Pow(sayi1, sayi2));
                            break;
                    }
                }

                else
                {
                    Console.WriteLine("Geçersiz bir tuşu bastınız  lütfen menüdeki numaralardan birini girin");
                }
                    }
                }
            }
        }
    

