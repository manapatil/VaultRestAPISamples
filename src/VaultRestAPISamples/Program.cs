using VaultRestAPISamples.Endpoints;

if (args.Length == 0)
{
    Console.Error.WriteLine("Usage: dotnet run -- <endpoint>");
    Console.Error.WriteLine("Endpoints:");
    Console.Error.WriteLine("  sessions:create   POST /api/vault/v2/sessions");
    return 1;
}

return args[0] switch
{
    "sessions:create" => await CreateSession.RunAsync(),
    _ => Unknown(args[0]),
};

static int Unknown(string name)
{
    Console.Error.WriteLine($"Unknown endpoint: {name}");
    return 1;
}
