namespace AgenciaTurismo.Services
{
    public class LogService
    {
        public static List<string> LogsEmMemoria { get; } = new();
        private static readonly string CaminhoArquivo = Path.Combine(Directory.GetCurrentDirectory(), "logs_sistema.txt");

        public Action<string> RegistrarLog { get; }

        public LogService()
        {
            // Encadeamento dos três métodos no Multicast Delegate
            RegistrarLog = LogToConsole;
            RegistrarLog += LogToFile;
            RegistrarLog += LogToMemory;
        }

        public void LogToConsole(string mensagem)
        {
            Console.WriteLine($"[CONSOLE {DateTime.Now:HH:mm:ss}] {mensagem}");
        }

        public void LogToFile(string mensagem)
        {
            File.AppendAllText(CaminhoArquivo, $"[FILE {DateTime.Now:yyyy-MM-dd HH:mm:ss}] {mensagem}{Environment.NewLine}");
        }

        public void LogToMemory(string mensagem)
        {
            LogsEmMemoria.Add($"[MEMORY {DateTime.Now:HH:mm:ss}] {mensagem}");
        }
    }
}
