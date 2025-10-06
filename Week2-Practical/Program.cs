public static class Program
{
    public static void PrintMenu()
    {
        Console.WriteLine("Please enter a valid option from below:");
        Console.WriteLine("1. Hello in French?");
        Console.WriteLine("2. Hello in Spanish?");
        Console.WriteLine("3. Hello in German?");
        Console.WriteLine("4. Hello in Italian?");
        Console.WriteLine("0. Exit application?");
        Console.ReadLine();
    }
    public static void Main()
    {
        PrintMenu();
        GetMessage();
    }

    public static void InputOption()
    {
        string option = Console.ReadLine().ToString();
    }
    public static void GetMessage()
    {
        string option = Console.ReadLine().ToString();
        switch (option)
        {
            case "1":
                Console.WriteLine("Bonjour");
                break;
            case "2":
                Console.WriteLine("Hola");
                break;
            case "3":
                Console.WriteLine("Hallo");
                break;
            case "4":
                Console.WriteLine("Ciao");
                break;
            case "0":
                Environment.Exit(0);
                break;
            default:
                break;
        }
    }
}
