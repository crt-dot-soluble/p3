using System.CommandLine;

namespace P3;

public class Program
{

    // Create 
    private RootCommand _rootCommand;
    private Option<uint> _countOption;
    private Option<string> _setOption;


    public static void Main(string[] args)
    {
        _ = new Program(args);
    }

    public Program(string[] args)
    {
        _rootCommand = new("P3 generates passwords based of pretty good defaults with options to customize length and content.");
        _countOption = new("--count", "-c")
        {
            Description = "Amount characters used in each password"
        };
        _setOption = new("--set", "-s")
        {
            Description = "Parsed to assemble the desired character set"
        };

        _rootCommand.Options.Add(_countOption);
        _rootCommand.Options.Add(_setOption);
        
        _rootCommand.SetAction(parseRes =>
        {
            var length = parseRes.GetValue<uint>(_countOption);
            var chars = parseRes.GetValue<string>(_setOption);

            Generator.BuildCharset(chars!, length);
            Console.WriteLine(Generator.Next(length));

        });

        _rootCommand.Parse(args).Invoke();
    }
}