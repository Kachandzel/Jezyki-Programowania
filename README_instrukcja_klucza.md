## Konfiguracja klucza API (wymagane przed uruchomieniem)

Projekt jest domyślnie ustawiony na model **Anthropic (Claude)**. Ze względów
bezpieczeństwa klucz API nie jest dołączony do repozytorium. Przed pierwszym
uruchomieniem należy wpisać własny klucz w pliku
`Properties/launchSettings.json`, w polu `ANTHROPIC_API_KEY`:

```json
"ANTHROPIC_API_KEY": "tu-wklej-swój-klucz",
```

Następnie uruchom projekt:

```
dotnet run
```

Alternatywnie można uruchomić lokalnie, bez klucza, przy użyciu Ollamy
(wymaga zainstalowanej Ollamy i pobranego modelu `ollama pull llama3.2`):

```
set VENDOR=ollama
dotnet run --no-launch-profile
```
