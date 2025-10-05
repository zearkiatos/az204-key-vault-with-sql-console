function build() {
    dotnet build KeyVaultWithSqlConsole.csproj
}

function run() {
    dotnet run --project KeyVaultWithSqlConsole.csproj
}