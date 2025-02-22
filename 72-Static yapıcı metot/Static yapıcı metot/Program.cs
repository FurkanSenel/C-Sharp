namespace Static_yapıcı_metot
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //static yapıcı metot parametre alamazlar.
            //static yapıcı metot sınıfa ait tüm yapıcılardan önce çalışır.
            //static yapıcı metot erişim belirleyicisi kullanamaz.
            //bir sınıf sadece bir static yapıcı metod içerebilir.

            Kullanıcı k1 = new Kullanıcı(1, "furkan", 22);
            k1.bilgileriGöster();
            k1.zamyap(700);

        }
    }
}
