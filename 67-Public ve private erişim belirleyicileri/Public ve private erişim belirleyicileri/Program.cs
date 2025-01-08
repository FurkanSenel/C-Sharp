namespace Public_ve_private_erişim_belirleyicileri
{
    class Program
    {
        //private ile diğer sınıflara erişilemez.
        //public ile diğer sınıflara erişilebilir.
        static void Main(string[] args)
        {
            Müşteri musteri1 = new Müşteri();
            musteri1.isim = "Furkan";
            musteri1.maasDeger = 20000;
            musteri1.cinsiyet = "Erkek";
        }
    }
}
