namespace _12_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            animal csirke = new animal();
            csirke.nev = "Csirke";
            csirke.kor = 1;
            csirke.haziallat = true;
            animal puma = new animal("Köllő Babett", 40);
            puma.haziallat = false;
            animal pingvin = new animal("Cody", 17, false);
        }
    }
}
