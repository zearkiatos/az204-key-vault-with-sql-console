using System;
using Microsoft.Data.SqlClient;
using System.Threading.Tasks;
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using Configuration;

class Program
{
    private static readonly string keyVaultUrl = AppConfiguration.KeyVaultBaseUrl;
    private static readonly string secretName = AppConfiguration.SecretName;

    static async Task Main(string[] args)
    {
        var tenantId = AppConfiguration.TenantId;
        var clientId = AppConfiguration.ClientId;
        var clientSecret = AppConfiguration.ClientSecret;

        if (string.IsNullOrEmpty(tenantId) || string.IsNullOrEmpty(clientId) || string.IsNullOrEmpty(clientSecret))
        {
            Console.WriteLine("Please configure the environment variables AZURE_TENANT_ID, AZURE_CLIENT_ID, and AZURE_CLIENT_SECRET.");
        }
        else
        {
            Console.WriteLine("Environment variables configured correctly:");
            Console.WriteLine($"AZURE_TENANT_ID: {tenantId}");
            Console.WriteLine($"AZURE_CLIENT_ID: {clientId}");
            Console.WriteLine($"AZURE_CLIENT_SECRET: {clientSecret}");
        }


        if (string.IsNullOrEmpty(tenantId) || string.IsNullOrEmpty(clientId) || string.IsNullOrEmpty(clientSecret))
        {
            Console.WriteLine("Please configure the environment variables AZURE_TENANT_ID, AZURE_CLIENT_ID, and AZURE_CLIENT_SECRET.");
            return;
        }

        var clientSecretCredential = new ClientSecretCredential(tenantId, clientId, clientSecret);
        var client = new SecretClient(new Uri(keyVaultUrl), clientSecretCredential);

        try
        {
            KeyVaultSecret secret = await client.GetSecretAsync(secretName);
            string connectionString = secret.Value;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string query = "SELECT TOP 1 * FROM Employees";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                Console.Write(reader.GetValue(i) + "\t");
                            }
                            Console.WriteLine();
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}