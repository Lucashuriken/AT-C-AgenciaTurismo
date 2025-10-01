// Services/DelegatesService.cs
namespace AgenciaTurismo.Services
{
    // PARTE 1.1 - Delegate Customizado para Cálculo de Descontos
    public delegate decimal CalculateDelegate(decimal preco);

    public class DelegatesService
    {
        // PARTE 1.1 - Método que aplica 10% de desconto
        public static decimal AplicarDesconto10Porcento(decimal preco)
        {
            return preco * 0.90m; // 90% do valor = 10% de desconto
        }

        // PARTE 1.2 - Multicast Delegate para Registro de Logs
        public static Action<string> LogDelegate;

        // Construtor estático para inicializar o multicast delegate
        static DelegatesService()
        {
            // Encadear os três métodos de log
            LogDelegate = LogToConsole;
            LogDelegate += LogToFile;
            LogDelegate += LogToMemory;
        }

        private static List<string> memoryLogs = new List<string>();

        // Método 1: Log no Console
        public static void LogToConsole(string mensagem)
        {
            Console.WriteLine($"[CONSOLE] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - {mensagem}");
        }

        // Método 2: Log em Arquivo
        public static void LogToFile(string mensagem)
        {
            try
            {
                string logPath = Path.Combine("wwwroot", "logs");
                Directory.CreateDirectory(logPath);

                string fileName = Path.Combine(logPath, $"log_{DateTime.Now:yyyyMMdd}.txt");
                string logEntry = $"[FILE] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - {mensagem}{Environment.NewLine}";

                File.AppendAllText(fileName, logEntry);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao gravar log em arquivo: {ex.Message}");
            }
        }

        // Método 3: Log em Memória
        public static void LogToMemory(string mensagem)
        {
            string logEntry = $"[MEMORY] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - {mensagem}";
            memoryLogs.Add(logEntry);

            // Manter apenas os últimos 100 logs
            if (memoryLogs.Count > 100)
            {
                memoryLogs.RemoveAt(0);
            }
        }

        public static List<string> GetMemoryLogs()
        {
            return new List<string>(memoryLogs);
        }

        // PARTE 1.3 - Func com Expressão Lambda
        // Recebe: número de participantes e preço
        // Retorna: valor total (participantes × preço)
        public static Func<int, decimal, decimal> CalcularValorTotal =
            (participantes, preco) => participantes * preco;

        // Método auxiliar para registrar operações
        public static void RegistrarOperacao(string operacao)
        {
            LogDelegate?.Invoke(operacao);
        }
    }
}