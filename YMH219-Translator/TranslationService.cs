using System.Text.Json;

namespace YMH219_Translator;

// Arayüze anlaşılır mesaj taşıyan hata türü
public class TranslationException : Exception
{
    public TranslationException(string message, Exception? inner = null) : base(message, inner) { }
}

// Çeviri işi arayüzden ayrı bu sınıfta (kapsülleme)
public class TranslationService : IDisposable
{
    private const int MaxLength = 500;
    private readonly HttpClient http = new() { Timeout = TimeSpan.FromSeconds(10) };

    public async Task<string> TranslateAsync(string text, string from, string to, CancellationToken token = default)
    {
        if (text.Length > MaxLength)
            throw new TranslationException($"Metin en fazla {MaxLength} karakter olabilir (şu an {text.Length}).");

        string url = "https://api.mymemory.translated.net/get" +
                     $"?q={Uri.EscapeDataString(text)}&langpair={Uri.EscapeDataString(from + "|" + to)}";

        try
        {
            using var response = await http.GetAsync(url, token);
            response.EnsureSuccessStatusCode();
            string json = await response.Content.ReadAsStringAsync(token);

            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            // responseStatus bazen sayı, bazen yazı olarak gelir
            var statusElement = root.GetProperty("responseStatus");
            int status = statusElement.ValueKind == JsonValueKind.Number
                ? statusElement.GetInt32()
                : int.Parse(statusElement.GetString() ?? "0");

            string translated = root.GetProperty("responseData")
                                    .GetProperty("translatedText").GetString() ?? "";

            if (status != 200)
                throw new TranslationException("Çeviri servisi hata döndürdü: " + translated);

            return translated;
        }
        catch (HttpRequestException ex)
        {
            throw new TranslationException(
                "Çeviri servisine ulaşılamadı. İnternet bağlantınızı kontrol edin.", ex);
        }
        catch (TaskCanceledException ex) when (!token.IsCancellationRequested)
        {
            throw new TranslationException("İstek zaman aşımına uğradı. Daha sonra tekrar deneyin.", ex);
        }
        catch (Exception ex) when (ex is JsonException || ex is KeyNotFoundException || ex is FormatException)
        {
            throw new TranslationException("Servisten beklenmeyen bir cevap geldi.", ex);
        }
    }

    public void Dispose() => http.Dispose();
}