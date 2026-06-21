#!/usr/bin/env -S dotnet --

using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

string outputDirectory = "./output";
bool overwrite = false;

if (args.Length > 0 && !string.IsNullOrWhiteSpace(args[0]))
{
    outputDirectory = args[0];
}

if (args.Length > 1 && !string.IsNullOrWhiteSpace(args[1]))
{
    if (!bool.TryParse(args[1], out overwrite))
    {
        Console.Out.WriteLine("[WRN] Invalid overwrite value, defaulting to 'false'");
        overwrite = false;
        return;
    }
}

Console.Out.WriteLine($"[INF] Writing to directory {outputDirectory}");
Console.Out.WriteLine(overwrite 
    ? "[INF] Overwriting existing file" 
    : "[INF] Appending to existing file"
);

List<ResourceData> CreateResources()
{
    var resources = new List<ResourceData>();
    
    while (true)
    {
        var newRes = new ResourceData()
        {
            Name = "",
            Symbol = "",
            Type = "organic",
            Rarity = "",
            Mass = 0,
            Value = 0,
            Colour = ""
        };

        try
        {
            newRes.Name = InputName();
            newRes.Symbol = InputSymbol(newRes.Name);
            newRes.Rarity = InputRarity(newRes.Name, newRes.Symbol);
            newRes.Mass = InputMass(newRes.Name, newRes.Symbol, newRes.Rarity);
            newRes.Value = InputValue(newRes.Name, newRes.Symbol, newRes.Rarity, newRes.Mass);
            newRes.Colour = "#aaaaaa";
            
            resources.Add(newRes);
            Console.Out.WriteLine($"[INF] Recorded resource {newRes.Name}");
        }
        catch (FinishInputException e)
        {
            return resources;
        }
    }
}

string InputName()
{
    Console.Out.WriteLine("name: ");
    return Input<string>();
}

string InputSymbol(string name)
{
    Console.Out.WriteLine($"name: {name}");
    Console.Out.WriteLine("symbol: ");
    return ToCamelCase(Input<string>());
}

string InputRarity(string name, string symbol)
{
    Console.Out.WriteLine($"name: {name}");
    Console.Out.WriteLine($"symbol: {symbol}");
    Console.Out.WriteLine("type: organic");
    int val = 0;
    do
    {
        Console.Out.WriteLine("rarity: common (1) | uncommon (2) | rare (3) | exotic (4) | unique (5)");
        val = Input<int>();
    } while (val is < 1 or > 5);
    return RarityValueToString(val);
}

float InputMass(string name, string symbol, string rarity)
{
    Console.Out.WriteLine($"name: {name}");
    Console.Out.WriteLine($"symbol: {symbol}");
    Console.Out.WriteLine("type: organic");
    Console.Out.WriteLine($"rarity: {rarity}");
    float val = -1;
    do
    {
        Console.Out.WriteLine("mass:");
        val = Input<float>();
    } while (val < 0);

    return val;
}

int InputValue(string name, string symbol, string rarity, float mass)
{
    Console.Out.WriteLine($"name: {name}");
    Console.Out.WriteLine($"symbol: {symbol}");
    Console.Out.WriteLine("type: organic");
    Console.Out.WriteLine($"rarity: {rarity}");
    Console.Out.WriteLine($"mass: {mass}");
    int val = 0;
    do
    {
        Console.Out.WriteLine("value:");
        val = Input<int>();
    } while (val < 1);

    return val;
}

string InputColour(string name, string symbol, string rarity, float mass, int value)
{
    Console.Out.WriteLine($"name: {name}");
    Console.Out.WriteLine($"symbol: {symbol}");
    Console.Out.WriteLine("type: organic");
    Console.Out.WriteLine($"rarity: {rarity}");
    Console.Out.WriteLine($"mass: {mass}");
    Console.Out.WriteLine($"value: {value}");
    string colour = "";
    do
    {
        Console.Out.WriteLine("colour: ");
        var input = Input<string>();
    } while (!ValidColour(colour));
    
    if (colour.StartsWith("#")) return colour.ToLower();
    return "#" + colour.ToLower();
    
    bool ValidColour(string colour)
    {
        return (colour.Length == 7 && colour.StartsWith("#"))
            || (colour.Length == 6 && !colour.StartsWith("#"));
    }
}

T Input<T>()
{
    if (typeof(T) != typeof(string) && typeof(T) != typeof(int) && typeof(T) != typeof(float)) throw new ArgumentException("Invalid type");
    
    string? input;
    bool isValid = false;
    while (!isValid)
    {
        input = Console.In.ReadLine();
        
        if (input is "stop" or "save")
            throw new FinishInputException();
        
        if (input is "q" or "quit" or "exit")
            throw new EarlyExitException();
        
        if (input is null) continue;
        if (typeof(T) == typeof(string)) return (T)(object)input;
        if (typeof(T) == typeof(int) && CheckValidInt(input, out int validInt)) return (T)(object)validInt;
        if (typeof(T) == typeof(float) && CheckValidFloat(input, out float validFloat)) return (T)(object)validFloat;
    }

    return default;
    
    bool CheckValidInt(string inout, out int output) => int.TryParse(inout, out output);
    bool CheckValidFloat(string inout, out float output) => float.TryParse(inout, out output);
}

try
{
    var resources = CreateResources();
    
    var orFile = Path.Combine(outputDirectory, "organic_resources.json");
    WriteToFile(resources, orFile);
}
catch (DirectoryNotFoundException) { Console.Out.WriteLine($"[ERR] One or more filenames contains invalid path");}
catch (FileNotFoundException) { Console.Out.WriteLine($"[ERR] One or more filenames could not be found"); }
catch (PathTooLongException) { Console.Out.WriteLine($"[ERR] Provided path is too long"); }
catch (UnauthorizedAccessException) { Console.Out.WriteLine($"[ERR] Unauthorised to access file"); }
catch (NotSupportedException) { Console.Out.WriteLine($"[ERR] Provided path is not supported"); }
catch (IOException) { Console.Out.WriteLine($"[ERR] An I/O error occurred"); }
catch (FormatException) { Console.Out.WriteLine($"[ERR] Failed to handle input data"); }
catch (EarlyExitException) { Console.Out.WriteLine($"[INF] Exiting early"); }

string ToCamelCase(string str) => str.Substring(0, 1).ToUpper() + str.Substring(1);

string RarityValueToString(int value) => value switch
{
    2 => "uncommon",
    3 => "rare",
    4 => "exotic",
    5 => "unique",
    _ => "common"
};

void WriteToFile(List<ResourceData> val, string path)
{
    if (overwrite)
    {
        using var writer = File.Open(path, FileMode.Create);
        JsonSerializer.Serialize(writer, val, JsonContext.Default.ListResourceData);
        Console.Out.WriteLine($"[INF] Wrote organic resources to {path}");
    }
    else
    {
        var existing = File.ReadAllText(path);
        List<ResourceData> existingResources = JsonSerializer.Deserialize<List<ResourceData>>(existing, JsonContext.Default.ListResourceData)
            ?? [];
        
        existingResources.AddRange(val);
        
        using var writer = File.Open(path, FileMode.Create);
        JsonSerializer.Serialize(writer, existingResources, JsonContext.Default.ListResourceData);
        Console.Out.WriteLine($"[INF] Appended organic resources to {path}");
    }
}

[JsonSourceGenerationOptions(
    WriteIndented = true,
    IncludeFields = true,
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase
)]
[JsonSerializable(typeof(List<ResourceData>))]
[JsonSerializable(typeof(List<ResourceData>))]
internal partial class JsonContext : JsonSerializerContext
{
}

class FinishInputException : Exception { }
class EarlyExitException : Exception { }
record ResourceData
{
    public required string Name;
    public required string Symbol;
    public required string Type;
    public required string Rarity;
    public required float Mass;
    public required int Value;
    public required string Colour;
}