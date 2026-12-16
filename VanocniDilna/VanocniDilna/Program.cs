namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!, zadejte jaké chcete");
        List<string> dareks = new List<string>();
        int darekCount = 0; 
        NacteniDarku(dareks);
        Console.WriteLine("tadyhle darecky dostanete:");
        for (int i = 0; i < dareks.Count; i++ )
        {
            Console.Write(i+1 + ")" + dareks[i] + ", ");
            darekCount++;
        }

        Console.WriteLine();
        Console.WriteLine("dárku jste dostali počet: " + darekCount);
    }
    static void NacteniDarku(List<string>dareks)
    { 
        string tmp = " ";
        while (tmp != "")
        {
            tmp = Console.ReadLine();
            if (tmp != "")
            {
                dareks.Add(tmp); 
            }
        }
    }
}
