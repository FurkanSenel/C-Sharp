namespace Static
{
    class Program
    {
        //metot static değilse class üzerinden direk erişilemez.
        //Static olmadan erişmek için referans girilmelidir.
        static void Main(string[] args)
        {
            Personel.isimyazdir();

            Personel.sayilarTopla(5, 10);
            Console.ReadLine();
        }
        //classta static olmadan referans ile erişim

        //static void main(string[] args)
        //{
        //Personel p1 = new Personel();
        //p1.isimyazdir2();

        //  Console.ReadLine();

        //}


    }
}
