namespace _12_08
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Madar golya = new Madar();
            golya.nev = "Gólya";
            golya.tollakSzama = 450;
            golya.Repul();
            golya.RepulIranyba("Észak");
        }
    }
}
