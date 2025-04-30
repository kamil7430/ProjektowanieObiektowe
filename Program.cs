using ProjektowanieObiektowe.GameControllers;
using System.Net;
using System.Text.RegularExpressions;

namespace ProjektowanieObiektowe;

public class Program
{
    private const int MIN_PORT = 1;
    private const int MAX_PORT = 65535;
    private const string IP_ADDRESS_REGEX = @"^((\d|[1-9]\d|1\d\d|2[0-4]\d|25[0-5])\.){3}(\d|[1-9]\d|1\d\d|2[0-4]\d|25[0-5])(?::(?:[0-9]|[1-9][0-9]{1,3}|[1-5][0-9]{4}|6[0-4][0-9]{3}|65[0-4][0-9]{2}|655[0-2][0-9]|6553[0-5]))?$";
    
    public static async Task Main(string[] args)
    {
        char? mode = null;
        int port = 5555;
        IPAddress address = new([127, 0, 0, 1]);
        if (args.Length > 0)
            ParseFromArgs(args, ref mode, ref port, ref address);
        else
            ParseFromConsole(ref mode, ref port, ref address);
        switch (mode)
        {
            case 's':
                var server = new ServerController(port);
                server.Run();
                break;
            case 'c':
                var client = new ClientController(address, port);
                await client.Run();
                break;
            default:
                throw new ArgumentException();
        }
    }

    private static void Usage()
    {
        Console.WriteLine("Invalid argument! Usage:\n\t--server [port]\nor\n\t--client [address:port]\nPort " +
            $"can be a number from range [{MIN_PORT}, {MAX_PORT}].");
        Environment.Exit(-1);
    }

    private static void ParseFromArgs(string[] args, ref char? mode, ref int port, ref IPAddress address)
    {
        if (args.Length > 2)
            Usage();
        try
        {
            switch (args[0])
            {
                case "--server":
                    mode = 's';
                    if (args.Length > 1)
                    {
                        port = int.Parse(args[1]);
                        if (port is < MIN_PORT or > MAX_PORT)
                            Usage();
                    }
                    break;
                case "--client":
                    mode = 'c';
                    if (args.Length > 1)
                    {
                        if (!Regex.IsMatch(args[1], IP_ADDRESS_REGEX))
                            Usage();
                        var arg = args[1].Split(':');
                        var adrParts = arg[0].Split('.');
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
                    break;
            }
        }
        catch (Exception)
        {
            Usage();
        }
    }

    private static void ParseFromConsole(ref char? mode, ref int port, ref IPAddress address)
    {
        while (true)
        {
            Console.WriteLine("Welcome to Dungeons!\nSelect if you want to be a server (S) or client (C)...");
            switch (Console.ReadKey(true).Key)
            {
                case ConsoleKey.S:
                    mode = 's';
                    while (true)
                    {
                        Console.Write("Type the port you want to use: ");
                        var input = Console.ReadLine();
                        if (int.TryParse(input, out port) && port is >= MIN_PORT and <= MAX_PORT) 
                            break;
                        Console.WriteLine($"Invalid input. Type a number between {MIN_PORT} and " +
                            $"{MAX_PORT} (inclusive).");
                    }
                    return;
                case ConsoleKey.C:
                    mode = 'c';
                    while (true)
                    {
                        Console.Write("Type the address and port you want to use (eg. 1.2.3.4:10): ");
                        var input = Console.ReadLine();
                        if (input == null || !Regex.IsMatch(input, IP_ADDRESS_REGEX))
                        {
                            Console.WriteLine("This IP address or port is invalid. Try again!");
                            continue;
                        }
                        var adrParts = input.Split(['.', ':']);
                        address = new([
                            (byte)int.Parse(adrParts[0]),
                            (byte)int.Parse(adrParts[1]),
                            (byte)int.Parse(adrParts[2]),
                            (byte)int.Parse(adrParts[3]),
                        ]);
                        port = int.Parse(adrParts[4]);
                        break;
                    }
                    return;
                default:
                    Console.WriteLine("This is not a valid input. Try again.");
                    break;
            }
        }
    }
}