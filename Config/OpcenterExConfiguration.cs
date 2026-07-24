namespace Opcenter.Execution.Services.Config
{
    public class OpcenterExConfiguration
    {
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; }
        public string DefaultUser { get; set; } = string.Empty;
        public string DefaultPassword { get; set; } = string.Empty;
    }
}
