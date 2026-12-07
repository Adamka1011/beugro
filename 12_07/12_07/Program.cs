namespace _12_07
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dino dino1 = new Dino();
            dino1.nev = "Rex";
            dino1.eletkor = 2;
            dino1.ragadozo = true;

            Dino dino2 = new Dino("Niggosaurus");
            dino2.eletkor = 10;
            dino2.ragadozo = true;

            Dino dino3 = new Dino("Dinó3", 4, false);
        }
    }
}
