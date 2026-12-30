using CORE.Concretes.Entities;
using DAL.Contexts;

namespace DAL
{
    // 97800000 ile başlayan ISBN'ler örnek veri.
    public static class SeedData
    {
        public static void AddTo(BookstoreContext context)
        {
            var sabahattinAli = new Author { FullName = "Sabahattin Ali" };
            var orhanVeliKanik = new Author { FullName = "Orhan Veli Kanık" };
            var cemalSureya = new Author { FullName = "Cemal Süreya" };
            var pauloCoelho = new Author { FullName = "Paulo Coelho" };
            var georgeOrwell = new Author { FullName = "George Orwell" };
            var albertCamus = new Author { FullName = "Albert Camus" };
            var stefanZweig = new Author { FullName = "Stefan Zweig" };

            var canYayinlari = new Publisher { Name = "Can Yayınları" };
            var yapiKrediYayinlari = new Publisher { Name = "Yapı Kredi Yayınları" };

            var roman = new Category { Name = "Roman" };
            var siir = new Category { Name = "Şiir" };

            context.Books.AddRange(
                new Book
                {
                    Title = "Kürk Mantolu Madonna",
                    Description = "Raif Efendi'nin Berlin'de tanıştığı Maria Puder'e duyduğu aşk.",
                    Isbn = "9789753638029",
                    PageCount = 160, Price = 45.5m, DiscountRate = 10, Stock = 20,
                    Author = sabahattinAli, Publisher = yapiKrediYayinlari, Category = roman
                },
                new Book
                {
                    Title = "İçimizdeki Şeytan",
                    Description = "Ömer ile Macide'nin aşkı ve Ömer'in kendi içindeki çatışması.",
                    Isbn = "9780000010018",
                    PageCount = 250, Price = 60.0m, DiscountRate = 0, Stock = 15,
                    Author = sabahattinAli, Publisher = yapiKrediYayinlari, Category = roman
                },
                new Book
                {
                    Title = "Kuyucaklı Yusuf",
                    Description = "Küçük yaşta ailesini kaybeden Yusuf'un kasabadaki mücadelesi.",
                    Isbn = "9780000010025",
                    PageCount = 220, Price = 55.0m, DiscountRate = 15, Stock = 12,
                    Author = sabahattinAli, Publisher = yapiKrediYayinlari, Category = roman
                },
                new Book
                {
                    Title = "Bütün Şiirleri",
                    Description = "Orhan Veli'nin şiirlerinin toplu baskısı.",
                    Isbn = "9780000010032",
                    PageCount = 200, Price = 80.0m, DiscountRate = 20, Stock = 0,
                    Author = orhanVeliKanik, Publisher = yapiKrediYayinlari, Category = siir
                },
                new Book
                {
                    Title = "Sevda Sözleri",
                    Description = "Cemal Süreya'nın şiirlerinden bir seçki.",
                    Isbn = "9780000010049",
                    PageCount = 320, Price = 90.0m, DiscountRate = 0, Stock = 8,
                    Author = cemalSureya, Publisher = yapiKrediYayinlari, Category = siir
                },
                new Book
                {
                    Title = "1984",
                    Description = "Herkesin sürekli gözetlendiği bir ülkede özgürlüğünü arayan Winston'ın hikâyesi.",
                    Isbn = "9780000010056",
                    PageCount = 350, Price = 95.0m, DiscountRate = 10, Stock = 25,
                    Author = georgeOrwell, Publisher = canYayinlari, Category = roman
                },
                new Book
                {
                    Title = "Hayvan Çiftliği",
                    Description = "Çiftliğin yönetimini ele geçiren hayvanların iktidar mücadelesi.",
                    Isbn = "9780000010063",
                    PageCount = 150, Price = 50.0m, DiscountRate = 0, Stock = 30,
                    Author = georgeOrwell, Publisher = canYayinlari, Category = roman
                },
                new Book
                {
                    Title = "Yabancı",
                    Description = "Topluma ve yaşadıklarına kayıtsız kalan Meursault'nun hikâyesi.",
                    Isbn = "9780000010070",
                    PageCount = 110, Price = 48.0m, DiscountRate = 0, Stock = 10,
                    Author = albertCamus, Publisher = canYayinlari, Category = roman
                },
                new Book
                {
                    Title = "Simyacı",
                    Description = "Çoban Santiago'nun rüyasının peşinden Mısır'a giden yolculuğu.",
                    Isbn = "9780000010087",
                    PageCount = 190, Price = 70.0m, DiscountRate = 25, Stock = 18,
                    Author = pauloCoelho, Publisher = canYayinlari, Category = roman
                },
                new Book
                {
                    Title = "Satranç",
                    Description = "Gemi yolculuğunda satranç maçının ardındaki sır.",
                    Isbn = "9780000010094",
                    PageCount = 80, Price = 35.0m, DiscountRate = 0, Stock = 3,
                    Author = stefanZweig, Publisher = canYayinlari, Category = roman
                });
        }
    }
}
