# SpeechApp

SpeechApp is a cross-platform voice-assisted invoice prototype built with .NET MAUI Blazor Hybrid and Blazor Web. It turns spoken or written requests into structured, editable invoice data through a shared C# application layer.

## Architecture

| Project | Responsibility |
| --- | --- |
| `SpeechApp` | Android .NET MAUI Blazor Hybrid host |
| `SpeechApp.Web` | Browser-based Blazor host |
| `SpeechApp.Shared` | Shared Razor components, invoice models, speech workflow, and AI integration |

## Highlights

- Shared UI and business workflow across mobile and web
- Browser speech-recognition integration
- Structured invoice extraction from natural-language input
- Environment-based AI credentials and endpoint configuration
- Editable customer, product, quantity, and price fields

## Technology

- C# and .NET 10
- .NET MAUI Blazor Hybrid
- Blazor Web and Razor Components
- `HttpClient` and JSON APIs
- Browser speech-recognition APIs

## Local configuration

The repository contains no credentials. Configure the AI integration locally:

```text
SPEECH_APP_GROQ_API_KEY=your-local-key
SPEECH_APP_AI_ENDPOINT=https://api.groq.com/openai/v1/chat/completions
```

## Build

```bash
dotnet build SpeechApp.Web/SpeechApp.Web.csproj -c Release
dotnet build SpeechApp/SpeechApp.csproj -c Release -f net10.0-android
```

This is a portfolio prototype. Production deployments should add authenticated server-side AI proxying, rate limiting, observability, and provider-specific data-retention controls.
