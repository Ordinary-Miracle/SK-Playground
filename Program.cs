using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.SemanticKernel;
using Microsoft.Extensions.Configuration;

namespace WeatherAgent
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables()
                .Build();

            var builder = Kernel.CreateBuilder();

            string? openAiApiKey = config["OpenAI:ApiKey"] ?? Environment.GetEnvironmentVariable("OPENAI_API_KEY");
            string openAiModel = config["OpenAI:Model"] ?? "gpt-4o-mini";

            if (string.IsNullOrEmpty(openAiApiKey))
            {
                Console.WriteLine("⚠️  请设置 OpenAI API Key！");
                Console.WriteLine("可以通过以下方式设置：");
                Console.WriteLine("  1. 创建 appsettings.json 文件");
                Console.WriteLine("  2. 设置环境变量 OPENAI_API_KEY");
                return;
            }

            builder.AddOpenAIChatCompletion(openAiModel, openAiApiKey);

            builder.Plugins.AddFromType<Plugins.WeatherPlugin>();

            var kernel = builder.Build();

            Console.WriteLine("🌤️  欢迎使用天气查询 Agent！");
            Console.WriteLine("--------------------------------");
            Console.WriteLine("你可以问我关于天气的问题，例如：");
            Console.WriteLine("- 北京今天的天气怎么样？");
            Console.WriteLine("- 上海明天会下雨吗？");
            Console.WriteLine("- 输入 'exit' 或 'quit' 退出");
            Console.WriteLine("--------------------------------\n");

            while (true)
            {
                Console.Write("👤 你: ");
                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                    continue;

                if (input.Equals("exit", StringComparison.OrdinalIgnoreCase) || 
                    input.Equals("quit", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("👋 再见！");
                    break;
                }

                Console.Write("🤖 Agent: ");
                try
                {
                    var result = await kernel.InvokePromptAsync(input);
                    Console.WriteLine(result);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ 出错了: {ex.Message}");
                }
                Console.WriteLine();
            }
        }
    }
}
