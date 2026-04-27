namespace csv1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] DatiArray = File.ReadAllLines("prodotti_abbigliamento.csv");
            double sommaprezzi=0;
            for(int i = 1;i < DatiArray.Length; i++)
            {
                string[] dati = DatiArray[i].Split(',');
                sommaprezzi= double.Parse(dati[3]);
            }

            double mediaprezzi = sommaprezzi / (DatiArray.Length - 1);
            Console.WriteLine("la media dei prezzi è :" + mediaprezzi);
            int prodottinondisponibili = 0;
            for(int i = 0; i < DatiArray.Length; i++)
            {
                string[] disponibilita = DatiArray[i].Split(',');
            }
        }
    }
}
