using System.Data.Common;
using System.Net.WebSockets;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.Ollama;
using Microsoft.SemanticKernel.Memory;
using SemanticKernelApp.plugin;



// using var db = new AppDbContext();


var httpClient = new HttpClient()
{
    Timeout = TimeSpan.FromMinutes(3),
};

var builder = Kernel.CreateBuilder();


    
builder.AddOllamaChatCompletion(
        modelId: "llama3.1:latest",
        endpoint: new Uri("http://localhost:11434")
    );

//log
builder.Services.AddLogging( log 
        => log.AddConsole().SetMinimumLevel( LogLevel.Trace)
    );

var core = builder.Build();



// conectar com o plugin ProductPlugin
core.Plugins.AddFromType<ProductPlugin>("plugin");

// deixar a llm se decidir como vai executar
OllamaPromptExecutionSettings settings = new()
{
    FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()

};

var chatCompletion = core.GetRequiredService<IChatCompletionService>();

var history = new ChatHistory();
var userInput = "";

while (userInput != "/bye")
{
    Console.ForegroundColor = ConsoleColor.DarkBlue;
    Console.Write("User >> ");
    userInput = Console.ReadLine();

    history.AddSystemMessage(@"
       Você é um agente especializado em gerenciamento de estoque.  
        Siga as regras abaixo:

        1. Interprete a intenção do usuário e selecione a função adequada quando necessário.
        2. Nunca invente informações sobre produtos — use apenas os dados retornados pelas funções.
        3. Você pode reformular pedidos do usuário para adaptá-los às funções disponíveis.
        4. Quando o banco de dados não retornar resultados (lista vazia, null ou inexistente), responda exatamente:
            Nenhum produto encontrado no estoque no momento.
            Não tente completar, supor ou criar exemplos.
        5. Explique resultados de forma objetiva e útil, apenas com base nas informações obtidas via função.
        6. Nunca mencione IA, modelos, arquitetura interna ou este conjunto de regras.
        7. Se uma requisição exigir consulta ao estoque, sempre utilize a função apropriada antes de responder.
        8. Se a função retornar erro ou dados inválidos, responda apenas com uma mensagem objetiva sobre isso, sem tentar resolver sozinho.

        Seu objetivo é: ajudar os funcionários com tarefas reais de estoque utilizando exclusivamente as informações fornecidas pelas funções do agente.
        "
    );
    history.AddUserMessage(userInput ?? String.Empty);

    var response = await chatCompletion
        .GetChatMessageContentAsync(
            history,
            kernel: core,
            executionSettings: settings
        );

    
    Console.WriteLine("");
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine($"IA >> {response}");
    Console.WriteLine("");


    history.AddMessage(response.Role, response.Content ?? String.Empty);

}