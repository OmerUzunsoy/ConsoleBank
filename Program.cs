using System;

namespace ConsoleBank
{
    class Program
    {
        // Sabit şifre (arka planda tanımlı)
        const string SIFRE = "1234";

        static void Main(string[] args)
        {
            // Bakiye değişkeni - döngü dışında tanımlandı (sıfırlanmaması için)
            decimal bakiye = 1000.00m; // Başlangıç bakiyesi

            // ==================== GİRİŞ EKRANI ====================
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║       CONSOLE BANK v1.0'a Hoşgeldiniz  ║");
            Console.WriteLine("╚════════════════════════════════════════╝");
            Console.WriteLine();

            // Şifre kontrolü
            bool girisBasarili = false;
            int denemeHakki = 3;

            while (!girisBasarili && denemeHakki > 0)
            {
                Console.Write("Lütfen şifrenizi girin: ");
                string? girilenSifre = Console.ReadLine();

                if (girilenSifre == SIFRE)
                {
                    girisBasarili = true;
                    Console.WriteLine("\n✓ Giriş başarılı! Ana menüye yönlendiriliyorsunuz...\n");
                }
                else
                {
                    denemeHakki--;
                    if (denemeHakki > 0)
                    {
                        Console.WriteLine($"✗ Hatalı şifre! Kalan deneme hakkı: {denemeHakki}\n");
                    }
                    else
                    {
                        Console.WriteLine("✗ Çok fazla hatalı deneme! Program kapatılıyor...");
                        return; // Programı kapat
                    }
                }
            }

            // ==================== ANA MENÜ DÖNGÜSÜ ====================
            bool devamEt = true;

            while (devamEt)
            {
                // Menüyü göster
                Console.WriteLine("╔════════════════════════════════════════╗");
                Console.WriteLine("║              ANA MENÜ                  ║");
                Console.WriteLine("╠════════════════════════════════════════╣");
                Console.WriteLine("║  1. Bakiye Sorgula                     ║");
                Console.WriteLine("║  2. Para Yatır                         ║");
                Console.WriteLine("║  3. Para Çek                           ║");
                Console.WriteLine("║  4. Çıkış                              ║");
                Console.WriteLine("╚════════════════════════════════════════╝");
                Console.Write("\nSeçiminizi yapın (1-4): ");

                string? secim = Console.ReadLine();
                Console.WriteLine();

                switch (secim)
                {
                    case "1":
                        // ========== BAKİYE SORGULA ==========
                        Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                        Console.WriteLine($"  Güncel Bakiyeniz: {bakiye:C2}");
                        Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
                        break;

                    case "2":
                        // ========== PARA YATIR ==========
                        Console.Write("Yatırmak istediğiniz tutarı girin: ");
                        string? yatirInput = Console.ReadLine();

                        if (decimal.TryParse(yatirInput, out decimal yatirilanTutar))
                        {
                            if (yatirilanTutar > 0)
                            {
                                bakiye += yatirilanTutar;
                                Console.WriteLine($"\n✓ {yatirilanTutar:C2} başarıyla yatırıldı.");
                                Console.WriteLine($"  Yeni Bakiyeniz: {bakiye:C2}");
                            }
                            else
                            {
                                Console.WriteLine("✗ Geçersiz tutar! Pozitif bir değer girmelisiniz.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("✗ Geçersiz giriş! Lütfen sayısal bir değer girin.");
                        }
                        break;

                    case "3":
                        // ========== PARA ÇEK ==========
                        Console.Write("Çekmek istediğiniz tutarı girin: ");
                        string? cekInput = Console.ReadLine();

                        if (decimal.TryParse(cekInput, out decimal cekilenTutar))
                        {
                            if (cekilenTutar <= 0)
                            {
                                Console.WriteLine("✗ Geçersiz tutar! Pozitif bir değer girmelisiniz.");
                            }
                            else if (cekilenTutar > bakiye)
                            {
                                // KRİTİK KONTROL: Yetersiz bakiye
                                Console.WriteLine("\n✗ Yetersiz Bakiye!");
                                Console.WriteLine($"  Mevcut bakiyeniz: {bakiye:C2}");
                                Console.WriteLine($"  Çekmek istediğiniz: {cekilenTutar:C2}");
                            }
                            else
                            {
                                bakiye -= cekilenTutar;
                                Console.WriteLine($"\n✓ {cekilenTutar:C2} başarıyla çekildi.");
                                Console.WriteLine($"  Yeni Bakiyeniz: {bakiye:C2}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("✗ Geçersiz giriş! Lütfen sayısal bir değer girin.");
                        }
                        break;

                    case "4":
                        // ========== ÇIKIŞ ==========
                        Console.WriteLine("Console Bank'ı kullandığınız için teşekkürler!");
                        Console.WriteLine("Güle güle...");
                        devamEt = false; // Döngüyü kır
                        break;

                    default:
                        Console.WriteLine("✗ Geçersiz seçim! Lütfen 1-4 arasında bir değer girin.");
                        break;
                }

                if (devamEt)
                {
                    Console.WriteLine("\nDevam etmek için bir tuşa basın...");
                    Console.ReadKey();
                    Console.Clear(); // Ekranı temizle
                }
            }
        }
    }
}
