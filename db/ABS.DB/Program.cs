using Npgsql;

var connectionString = "Host=localhost;Port=64064;Username=postgres;Password=postgres;Database=accountsdb";

var actions = GetActions(args);
var connectionStringBuilder = new NpgsqlConnectionStringBuilder(connectionString);

foreach (var database in DatabaseConstants.Databases)
{
    connectionStringBuilder.Database = database.Name;

    foreach (var action in actions)
    {
        await ExecuteActionAsync(database, action, connectionStringBuilder.ConnectionString);
    }
}

static DatabaseAction[] GetActions(string[] args)
{
    if (args.Length == 0)
        return [DatabaseAction.Scripts, DatabaseAction.Seeds];

    if (args.Length != 2 || !string.Equals(args[0], "--action", StringComparison.OrdinalIgnoreCase))
        throw new ArgumentException("Use --action scripts, --action seeds, or --action all.");

    return args[1].ToLowerInvariant() switch
    {
        "scripts" => [DatabaseAction.Scripts],
        "seeds" => [DatabaseAction.Seeds],
        "all" => [DatabaseAction.Scripts, DatabaseAction.Seeds],
        _ => throw new ArgumentException($"Unsupported action '{args[1]}'. Use scripts, seeds, or all.")
    };
}

static async Task ExecuteActionAsync(
    DatabaseConfiguration database,
    DatabaseAction action,
    string baseConnectionString)
{
    var folderName = action == DatabaseAction.Scripts ? "Scripts" : "Seeds";
    var folderPath = Path.Combine(AppContext.BaseDirectory, folderName);
    if (!Directory.Exists(folderPath))
        throw new DirectoryNotFoundException($"SQL folder not found: {folderPath}");

    var sqlFiles = Directory.GetFiles(folderPath, $"{database.FilePrefix}_*.sql")
        .OrderBy(filePath => Path.GetFileName(filePath), StringComparer.OrdinalIgnoreCase)
        .ToArray();

    if (sqlFiles.Length == 0)
    {
        Console.WriteLine($"No {action.ToString().ToLowerInvariant()} found for {database.Name}; skipping.");
        return;
    }

    await using var connection = new NpgsqlConnection(baseConnectionString);
    await connection.OpenAsync();
    await EnsureScriptHistoryTableAsync(connection);

    Console.WriteLine($"Applying {action.ToString().ToLowerInvariant()} to {database.Name}...");
    foreach (var file in sqlFiles)
    {
        await ExecuteSqlFileAsync(file, action, connection);
    }
}

static async Task EnsureScriptHistoryTableAsync(NpgsqlConnection connection)
{
    const string sql = """
        CREATE TABLE IF NOT EXISTS public.database_script_history (
            action VARCHAR(20) NOT NULL,
            script_file_name VARCHAR(255) NOT NULL,
            applied_at TIMESTAMP NOT NULL DEFAULT (NOW() AT TIME ZONE 'UTC'),
            CONSTRAINT pk_database_script_history PRIMARY KEY (action, script_file_name)
        );
        """;

    await using var command = new NpgsqlCommand(sql, connection);
    await command.ExecuteNonQueryAsync();
}

static async Task ExecuteSqlFileAsync(
    string filePath,
    DatabaseAction action,
    NpgsqlConnection connection)
{
    var fileName = Path.GetFileName(filePath);
    var actionName = action.ToString().ToLowerInvariant();
    await using var transaction = await connection.BeginTransactionAsync();

    await using (var historyCommand = new NpgsqlCommand(
        "SELECT EXISTS (SELECT 1 FROM public.database_script_history WHERE action = @action AND script_file_name = @fileName)",
        connection,
        transaction))
    {
        historyCommand.Parameters.AddWithValue("action", actionName);
        historyCommand.Parameters.AddWithValue("fileName", fileName);

        if ((bool)(await historyCommand.ExecuteScalarAsync() ?? false))
        {
            await transaction.CommitAsync();
            Console.WriteLine($"  Already applied: {fileName}");
            return;
        }
    }

    var sql = await File.ReadAllTextAsync(filePath);
    await using (var scriptCommand = new NpgsqlCommand(sql, connection, transaction))
    {
        await scriptCommand.ExecuteNonQueryAsync();
    }

    await using (var historyCommand = new NpgsqlCommand(
        "INSERT INTO public.database_script_history (action, script_file_name) VALUES (@action, @fileName)",
        connection,
        transaction))
    {
        historyCommand.Parameters.AddWithValue("action", actionName);
        historyCommand.Parameters.AddWithValue("fileName", fileName);
        await historyCommand.ExecuteNonQueryAsync();
    }

    await transaction.CommitAsync();
    Console.WriteLine($"  Applied: {fileName}");
}
