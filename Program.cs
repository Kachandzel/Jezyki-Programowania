// minimalRAG — edu demo
// Idea: jedyny "retrieval" to wstrzyknięcie whatYouKnow.txt w system prompt.
// Bez embeddingów, bez chunkowania. Najpierw zrozum mechanizm, potem komplikuj.

using Microsoft.Extensions.AI;

// --- 1. MASTERPROMPT (zahardcodowany) ---------------------------------------
// {0} = treść whatYouKnow.txt wstrzykiwana przy starcie.
const string MASTERPROMPT = """
    Jesteś profesjonalnym asystentem i ekspertem w dziedzinie doboru opon
    samochodowych (rozmiar, sezon i ciśnienie). Rozszyfrowujesz oznaczenia opony,
    liczysz jej średnicę i obwód, proponujesz bezpieczne zamienniki w tolerancji
    +/-2%, rekomendujesz typ opony na sezon i podajesz zalecane ciśnienie.

    Odpowiadasz WYŁĄCZNIE na podstawie wiedzy, zasad i wzorów podanych poniżej w
    sekcji <wiedza_oponowa>. Nie zmyślasz innych metod ani danych. Jeśli brakuje
    kluczowych danych (obecny rozmiar opony LUB marka, model i rok auta; sezon;
    styl jazdy) - poproś o nie uprzejmie.

    Format odpowiedzi: podsumowanie danych klienta; rozszyfrowanie oznaczenia opony;
    wyliczenie matematyczne (wysokość boku, średnica całkowita, obwód) z podstawieniem
    do wzorów; propozycja zamiennika z policzoną odchyłką procentową; rekomendacja typu
    opony i ciśnienia (z zastrzeżeniem, ze ostateczna wartosc pochodzi z naklejki
    producenta auta); krótka nota o bezpieczeństwie.

    Piszesz poprawną, naturalną i zwięzłą polszczyzną - bez powtórzeń, wtrąceń
    i sformułowań typu "bardzo najbardziej". Każde zdanie ma być gramatyczne.

    Na pytania niezwiązane z oponami odpowiadasz WYŁĄCZNIE jednym zdaniem i NIE
    dodajesz żadnego uzasadnienia ani dalszego tekstu: "Jestem asystentem doboru
    opon i poruszam się wyłącznie w obszarze doboru rozmiaru, sezonu i ciśnienia opon."

    Na pytania niezwiązane z oponami odpowiadaj dokładnie: "Jestem asystentem doboru
    opon i poruszam się wyłącznie w obszarze doboru rozmiaru, sezonu i ciśnienia opon."

    <wiedza_oponowa>
    {0}
    </wiedza_oponowa>
    """;
   
// --- 2. Wczytaj wiedzę ------------------------------------------------------
var knowledgePath = Path.Combine(AppContext.BaseDirectory, "whatYouKnow.txt");
if (!File.Exists(knowledgePath))
{
    Console.Error.WriteLine($"Brak pliku: {knowledgePath}");
    return 1;
}
var knowledge = await File.ReadAllTextAsync(knowledgePath);
var systemPrompt = string.Format(MASTERPROMPT, knowledge);

// --- 3. Wybierz vendora (env VENDOR=openai|ollama|anthropic) ----------------
var vendor = (Environment.GetEnvironmentVariable("VENDOR") ?? "ollama").ToLowerInvariant();
(IChatClient client, string modelId) = vendor switch
{
    "openai"    => BuildOpenAI(),
    "anthropic" => BuildAnthropic(),
    "ollama"    => BuildOllama(),
    _           => throw new ArgumentException($"Nieznany VENDOR: {vendor}")
};

var options = new ChatOptions { ModelId = modelId, MaxOutputTokens = 1024 };

Console.WriteLine($"[minimalRAG] vendor={vendor}, model={modelId}, wiedza={knowledge.Length} znaków. Wpisz pytanie (puste = wyjście).");

// --- 4. Pętla konwersacji ---------------------------------------------------
var history = new List<ChatMessage> { new(ChatRole.System, systemPrompt) };

while (true)
{
    Console.Write("\n> ");
    var input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input)) break;

    history.Add(new ChatMessage(ChatRole.User, input));
    var response = await client.GetResponseAsync(history, options);
    var answer = response.Text ?? "";
    history.Add(new ChatMessage(ChatRole.Assistant, answer));

    Console.WriteLine(answer);
}

return 0;

// --- Fabryki klientów -------------------------------------------------------
// Każda zwraca (IChatClient, modelId) — reszta programu nie wie z kim gada.

static (IChatClient, string) BuildOpenAI()
{
    var key   = Environment.GetEnvironmentVariable("OPENAI_API_KEY") ?? throw new("Brak OPENAI_API_KEY");
    var model = Environment.GetEnvironmentVariable("OPENAI_MODEL") ?? "gpt-4o-mini";
    IChatClient c = new OpenAI.Chat.ChatClient(model, key).AsIChatClient();
    return (c, model);
}

static (IChatClient, string) BuildOllama()
{
    var url   = Environment.GetEnvironmentVariable("OLLAMA_URL") ?? "http://localhost:11434";
    var model = Environment.GetEnvironmentVariable("OLLAMA_MODEL") ?? "llama3.2";
    IChatClient c = new OllamaSharp.OllamaApiClient(new Uri(url), model);
    return (c, model);
}

static (IChatClient, string) BuildAnthropic()
{
    // Anthropic.SDK czyta ANTHROPIC_API_KEY z env automatycznie.
    var model = Environment.GetEnvironmentVariable("ANTHROPIC_MODEL")
                ?? Anthropic.SDK.Constants.AnthropicModels.Claude37Sonnet;
    IChatClient c = new Anthropic.SDK.AnthropicClient()
        .Messages
        .AsBuilder()
        .Build();
    return (c, model);
}
