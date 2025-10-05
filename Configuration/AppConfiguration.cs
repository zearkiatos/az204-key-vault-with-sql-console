using DotNetEnv;

namespace Configuration
{
    public static class AppConfiguration
    {
        static AppConfiguration()
        {
            Env.Load();
        }

        public static string KeyVaultBaseUrl => 
            Environment.GetEnvironmentVariable("AZURE_KEY_VAULT_URL") 
            ?? throw new InvalidOperationException("AZURE_KEY_VAULT_URL environment variable is not set");

        public static string SecretName => 
            Environment.GetEnvironmentVariable("SECRET_NAME") 
            ?? throw new InvalidOperationException("SECRET_NAME environment variable is not set");
            
        public static string TenantId =>
            Environment.GetEnvironmentVariable("AZURE_TENANT_ID")
            ?? throw new InvalidOperationException("AZURE_TENANT_ID environment variable is not set");

        public static string ClientId => 
            Environment.GetEnvironmentVariable("AZURE_CLIENT_ID") 
            ?? throw new InvalidOperationException("AZURE_CLIENT_ID environment variable is not set");

        public static string ClientSecret => 
            Environment.GetEnvironmentVariable("AZURE_CLIENT_SECRET") 
            ?? throw new InvalidOperationException("AZURE_CLIENT_SECRET environment variable is not set");

        public static void ValidateConfiguration()
        {
            try
            {
                _ = KeyVaultBaseUrl;
                _ = SecretName;
                _ = TenantId;
                _ = ClientId;
                _ = ClientSecret;
                Console.WriteLine("✓ Configuration validation passed");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"✗ Configuration validation failed: {ex.Message}");
                throw;
            }
        }
    }
}