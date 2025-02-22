namespace Kapsülleme
{
    class Program
    {
        static void Main(string[] args)
        {
            //getter setter metotlar
            //property ile
            //setter metodu atama yapmak için kullanılır.
            //getter metodu değeri almak için kullanılır.

            Öğrenci ogrenci1 = new Öğrenci();
            ogrenci1.setİsim("Furkan");
            string gelenİsim = ogrenci1.getİsim();
            if (gelenİsim == "Furkan")
            {
                Console.WriteLine("Başarılı");
            }
            else
            {
                Console.WriteLine("Başarısız");
            }
        }
    }
}
