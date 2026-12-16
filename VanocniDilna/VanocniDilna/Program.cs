namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!, zadejte jaké chcete");
        List<string> dareks = new List<string>();
        NacteniDarku(dareks);
        Console.WriteLine("tadyhle darecky dostanete:");
        foreach (string darecke in dareks)
        {
            Console.Write(darecke + ", ");
        }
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
