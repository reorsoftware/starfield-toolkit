#!/usr/bin/env -S dotnet --

using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

string inputDirectory = "./input";
string outputDirectory = "./output";
bool overwrite = true;
bool generateTs = true;

if (args.Length > 0 && !string.IsNullOrWhiteSpace(args[0]))
{
    inputDirectory = args[0];
}
if (args.Length > 1 && !string.IsNullOrWhiteSpace(args[1]))
{
    outputDirectory = args[1];
}
if (args.Length > 2 && !string.IsNullOrWhiteSpace(args[2]))
{
    if (!bool.TryParse(args[2], out overwrite))
    {
        Console.Out.WriteLine("[WRN] Invalid overwrite value, defaulting to 'true'");
        overwrite = true;
        return;
    }
}

if (args.Length > 3 && !string.IsNullOrWhiteSpace(args[2]))
{
    if (!bool.TryParse(args[3], out overwrite))
    {
        Console.Out.WriteLine("[WRN] Invalid typescript generation value, defaulting to 'true'");
        generateTs = true;
        return;
    }
}
Console.Out.WriteLine($"[INF] Reading from {inputDirectory}");
Console.Out.WriteLine($"[INF] Writing to directory {outputDirectory}");
Console.Out.WriteLine($"[INF] Overwriting {(overwrite ? "enabled" : "disabled")}");

List<BodyData> GenerateBodies(string path)
{
    using var file = File.OpenRead(path);
    using StreamReader text = new StreamReader(file);
    
    var bodies = new List<BodyData>();
    for (int i = 0; !text.EndOfStream; i++)
    {
        // skip header by reading and ignoring
        if (i == 0) { text.ReadLine(); continue; }

        var line = text.ReadLine();
        if (string.IsNullOrWhiteSpace(line)) continue;

        var data = line.Split(',');
        if (data.Length != 24)
        {
            Console.Out.WriteLine($"[WRN] Ignoring line {i} with invalid length {data.Length}");
            continue;
        }

        var newBody = new BodyData
        {
            PlanetName = data[0],
            PlanetNameAlternative = data[1],
            Key = data[2],
            CelestialType = data[3],
            BodyType = data[4],
            StarSystem = data[5],
            Level = 0, // 6
            Gravity = 0, // 7
            TemperatureScale = data[8],
            AtmosphereScale = data[9],
            MagnetosphereScale = data[10],
            WaterScale = data[11],
            // EXTRA: planet_resources column at pos [12]
            FaunaScale = data[13],
            FloraScale = data[14],
            Biomes = [],
            // EXTRA: water_simple column at pos [16]
            TemperatureIntensity = 0, // 17
            PressureIntensity = 0, // 18
            AtmosphereIntensity = 0, // 19
            GravityIntensity = 0, // 20
            Inorganics = [],
            Organics = [],
            Farmable = []
        };
        
        int.TryParse(data[6], out newBody.Level);
        float.TryParse(data[7], out newBody.Gravity);
        int.TryParse(data[17], out newBody.TemperatureIntensity);
        int.TryParse(data[18], out newBody.PressureIntensity);
        int.TryParse(data[19], out newBody.AtmosphereIntensity);
        int.TryParse(data[20], out newBody.GravityIntensity);
        
        var biomes = data[15].Split(';');
        newBody.Biomes = biomes.Length == 1 && string.IsNullOrWhiteSpace(biomes[0]) ? [] : biomes;
        var inorganics = data[21].Split(';');
        newBody.Inorganics = inorganics.Length == 1 && string.IsNullOrWhiteSpace(inorganics[0]) ? [] : inorganics;
        var organics = data[22].Split(';');
        newBody.Organics = organics.Length == 1 && string.IsNullOrWhiteSpace(organics[0]) ? [] : organics;
        var farmable = data[23].Split(';');
        newBody.Farmable = farmable.Length == 1 && string.IsNullOrWhiteSpace(farmable[0]) ? [] : farmable;
        
        bodies.Add(newBody);
    }
    return bodies;
}

List<ResourceData> GenerateInorganicResources(string path)
{
    using var file = File.OpenRead(path);
    using StreamReader text = new StreamReader(file);
    
    var resources = new List<ResourceData>();
    for (int i = 0; !text.EndOfStream; i++)
    {
        // skip header by reading and ignoring
        if (i == 0)
        {
            text.ReadLine();
            continue;
        }

        var line = text.ReadLine();
        if (string.IsNullOrWhiteSpace(line)) continue;

        var data = line.Split(',');
        if (data.Length != 6)
        {
            Console.Out.WriteLine($"[WRN] Ignoring line {i} with invalid length {data.Length}");
            continue;
        }

        var newResource = new ResourceData()
        {
            Symbol = data[0],
            Name = data[1],
            Type = "inorganic",
            Rarity = "common", // data[2],
            Mass = 0, //data[3],
            Value = 0,// data[4],
            Colour = data[5]
        };
        
        if (int.TryParse(data[2], out var rarity)) newResource.Rarity = RarityValueToString(rarity);
        float.TryParse(data[3], out newResource.Mass);
        int.TryParse(data[4], out newResource.Value);
        
        resources.Add(newResource);
    }

    return resources;
}

void WriteToFile<T>(T val, JsonTypeInfo<T> info, string path, string msg = "Wrote to file")
{
    using var writer = File.Open(path, overwrite ? FileMode.Create : FileMode.OpenOrCreate);
    JsonSerializer.Serialize(writer, val, info);
    Console.Out.WriteLine($"[INF] {msg} {path}");
}

string RarityValueToString(int value) => value switch
{
    2 => "uncommon",
    3 => "rare",
    4 => "exotic",
    5 => "unique",
    _ => "common"
};


try
{
    var inputBodies = Path.Combine(inputDirectory, "body_data.csv");
    var inputInorganicResources = Path.Combine(inputDirectory, "inorganic_resources.csv");
    
    var bodies = GenerateBodies(inputBodies);
    Console.Out.WriteLine($"[INF] Converted {bodies.Count} bodies");
    
    var bodyFile = Path.Combine(outputDirectory, "body_data.json");
    WriteToFile(bodies, JsonContext.Default.ListBodyData, bodyFile, "Wrote bodies to file");

    var resources = GenerateInorganicResources(inputInorganicResources);
    Console.Out.WriteLine($"[INF] Converted {resources.Count} resources");
    
    var irFile = Path.Combine(outputDirectory, "inorganic_resources.json");
    WriteToFile(resources, JsonContext.Default.ListResourceData, irFile, "Wrote resources to file");
    
    if (generateTs)
    {
        var bodyTsFile = Path.Combine(outputDirectory, "body_data.d.ts");
        var resourceTsFile = Path.Combine(outputDirectory, "resource.d.ts");
        using var bodyTsWriter = File.Open(bodyTsFile, overwrite ? FileMode.Create : FileMode.OpenOrCreate);
        using var resourceTsWriter = File.Open(resourceTsFile, overwrite ? FileMode.Create : FileMode.OpenOrCreate);
        using var bodyTsStream = new StreamWriter(bodyTsWriter);
        using var resourceTsStream = new StreamWriter(resourceTsWriter);
        bodyTsStream.Write(TypeToTypeScriptType<BodyData>());
        resourceTsStream.Write(TypeToTypeScriptType<ResourceData>());
        Console.Out.WriteLine($"[INF] Wrote typescript type to output file {bodyTsFile}");
        Console.Out.WriteLine($"[INF] Wrote typescript type to output file {resourceTsFile}");
    }
    
    Console.Out.WriteLine("[INF] Done");
    
}
catch (DirectoryNotFoundException) { Console.Out.WriteLine($"[ERR] One or more filenames contains invalid path");}
catch (FileNotFoundException) { Console.Out.WriteLine($"[ERR] One or more filenames could not be found"); }
catch (PathTooLongException) { Console.Out.WriteLine($"[ERR] Provided path is too long"); }
catch (UnauthorizedAccessException) { Console.Out.WriteLine($"[ERR] Unauthorised to access file"); }
catch (NotSupportedException) { Console.Out.WriteLine($"[ERR] Provided path is not supported"); }
catch (IOException) { Console.Out.WriteLine($"[ERR] An I/O error occurred"); }
catch (FormatException) { Console.Out.WriteLine($"[ERR] Failed to handle input data"); }

string TypeToTypeScriptType<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)] T>()
{
    var fields = typeof(T)
        .GetFields();
    
    var sb = new StringBuilder();
    sb.Append("export interface ");
    sb.Append(typeof(T).Name);
    sb.AppendLine(" {");
    sb.AppendJoin(",\n", fields.Select(ToTypeScriptType));
    sb.Append("\n}");
    return sb.ToString();
    
    string ToCamelCase(string str) => string.Concat(str.Select((c, i) => i == 0 ? char.ToLower(c) : c));
    string ToTypeScriptType(FieldInfo f)
    {
        if (f.FieldType == typeof(string)) return $"  {ToCamelCase(f.Name)}: string";
        if (f.FieldType == typeof(string[])) return $"  {ToCamelCase(f.Name)}: string[]";
        if (f.FieldType == typeof(int)) return $"  {ToCamelCase(f.Name)}: number";
        if (f.FieldType == typeof(float)) return $"  {ToCamelCase(f.Name)}: number";
        return "";
    }
}

[JsonSourceGenerationOptions(
    WriteIndented = true,
    IncludeFields = true,
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase
    )]
[JsonSerializable(typeof(List<BodyData>))]
[JsonSerializable(typeof(List<ResourceData>))]
internal partial class JsonContext : JsonSerializerContext
{
}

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

record BodyData
{
    public required string PlanetName;
    public required string PlanetNameAlternative;
    public required string Key;
    public required string CelestialType;
    public required string BodyType;
    public required string StarSystem;
    public required int Level;
    public required float Gravity;
    public required string TemperatureScale;
    public required string AtmosphereScale;
    public required string MagnetosphereScale;
    public required string WaterScale;
    public required string FaunaScale;
    public required string FloraScale;
    public required string[] Biomes;
    public required int TemperatureIntensity;
    public required int PressureIntensity;
    public required int AtmosphereIntensity;
    public required int GravityIntensity;
    public required string[] Inorganics;
    public required string[] Organics;
    public required string[] Farmable;

    
}


