using Npgsql;

var connectionString = "Host=localhost;Port=64064;Username=postgres;Password=postgres;Database=accountsdb";
var runSeeds = args.Contains("--seed") || args.Length == 0; // Runs seeds by default; pass --no-seed to skip

var scriptsFolder = Path.Combine(AppContext.BaseDirectory, "Scripts");
var seedsFolder = Path.Combine(AppContext.BaseDirectory, "Seeds");

await using var conn = new NpgsqlConnection(connectionString);
await conn.OpenAsync();

await using var transaction = await conn.BeginTransactionAsync();

try
{
    Console.WriteLine("Running schema scripts...");
    await ExecuteSqlFolderAsync(scriptsFolder, conn, transaction);

    if (runSeeds && !args.Contains("--no-seed"))
    {
        Console.WriteLine("\nRunning seed scripts...");
        await ExecuteSqlFolderAsync(seedsFolder, conn, transaction);
    }

    await transaction.CommitAsync();
    Console.WriteLine("\nDatabase setup completed successfully.");
}
catch (Exception ex)
{
    await transaction.RollbackAsync();
    Console.WriteLine($"Error occurred. Rolled back transaction: {ex.Message}");
    throw;
}

static async Task ExecuteSqlFolderAsync(string folderPath, NpgsqlConnection conn, NpgsqlTransaction transaction)
{
    if (!Directory.Exists(folderPath))
    {
        Console.WriteLine($"Folder not found, skipping: {folderPath}");
        return;
    }

    var sqlFiles = Directory.GetFiles(folderPath, "*.sql")
                            .OrderBy(f => f)
                            .ToList();

    foreach (var file in sqlFiles)
    {
        var sql = await File.ReadAllTextAsync(file);
        await using var cmd = new NpgsqlCommand(sql, conn, transaction);
        await cmd.ExecuteNonQueryAsync();

        Console.WriteLine($"  Executed: {Path.GetFileName(file)}");
    }
}