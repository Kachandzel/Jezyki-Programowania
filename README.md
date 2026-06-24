# minimalRAG

Najprostszy "RAG" jaki istnieje: jeden plik `whatYouKnow.txt`, wstrzyknięty
w masterprompt przy starcie. Bez embeddingów, bez vector store, bez chunkowania.

Najpierw zrozum mechanizm wstrzykiwania kontekstu — dopiero potem dobudowuj retrieval.

## Setup

```
dotnet restore
```

## Odpalenie

### Ollama (lokalnie, bez klucza)
```
ollama pull llama3.2
dotnet run
```

### OpenAI
```
set VENDOR=openai
set OPENAI_API_KEY=sk-...
dotnet run
```

### Anthropic
```
set VENDOR=anthropic
set ANTHROPIC_API_KEY=sk-ant-...
dotnet run
```

## Eksperymenty dla studenta

1. Zmień `whatYouKnow.txt`, zapytaj o coś nowego — odpowie z bazy.
2. Zapytaj o coś, czego NIE ma w pliku — model powinien powiedzieć "nie wiem".
3. Przełącz vendora — kod aplikacji się NIE zmienia, tylko fabryka.
4. Daję dziesięciokrotnie większy `whatYouKnow.txt` — gdzie pęka? (Limit kontekstu modelu.)
   To jest powód dla którego prawdziwy RAG robi retrieval zamiast wpychać wszystko.
