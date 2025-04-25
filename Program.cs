using ProjektowanieObiektowe.GameControllers;
using System.Net;

namespace ProjektowanieObiektowe;

public class Program
{
    static void Main(string[] args)
    {
        char? mode = null;
        int port = 5555;
        IPAddress address = new([127, 0, 0, 1]);
        if (args.Length > 0)
        {
            if (args.Length > 2)
            {
                Usage();
                return;
            }
            try
            {
                switch (args[0])
                {
                    case "--server":
                        mode = 's';
                        if (args.Length > 1)
                            port = int.Parse(args[1]);
                        break;
                    case "--client":
                        mode = 'c';
                        if (args.Length > 1)
                        {
                            string[] arg = args[1].Split(':');
                            if (arg.Length != 2)
                            {
                                Usage();
                                return;
                            }
                            string[] adrParts = arg[0].Split('.');
                            if (adrParts.Length != 4)
                            {
                                Usage();
                                return;
                            }
                            address = new([
                                (byte)int.Parse(adrParts[0]),
                                (byte)int.Parse(adrParts[1]),
                                (byte)int.Parse(adrParts[2]),
                                (byte)int.Parse(adrParts[3]),
                            ]);
                            port = int.Parse(arg[1]);
                        }
                        break;
                    default:
                        Usage();
                        return;
                }
            }
            catch (FormatException)
            {
                Usage();
                return;
            }
        }
        else
        {

        }
        Console.WriteLine(address);
        Console.WriteLine(port);
        Console.ReadKey(true);

        GameController.Run();
    }
    private static void Usage()
        => Console.WriteLine("Invalid argument! Usage:\n\t--server [port]\nor\n\t--client [address:port]");
}