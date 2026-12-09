using GTranslate.Translators;
using PalidArt.Admin.BL.Services.Abstracts.External;

namespace PalidArt.Admin.BL.Services.Implements.External;
public class TranslationService : ITranslationService
{
    private readonly AggregateTranslator _translator;

    public TranslationService()
    {
        _translator = new AggregateTranslator();
    }

    public async Task<Dictionary<string, string>> TranslateTextAsync(
        string text,
        string sourceLang = "az",
        string[]? targetLangs = null)
    {
        targetLangs ??= new[] { "az", "en", "ru" };
        var result = new Dictionary<string, string>();

        if (string.IsNullOrWhiteSpace(text))
        {
            foreach (var lang in targetLangs) result[lang] = string.Empty;
            return result;
        }

        foreach (var lang in targetLangs)
        {
            if (lang.Equals(sourceLang, StringComparison.OrdinalIgnoreCase))
            {
                result[lang] = text;
                continue;
            }

            try
            {
                var translation = await _translator.TranslateAsync(text, lang, sourceLang);
                result[lang] = translation.Translation;
            }
            catch
            {
                // Tərcümə API-də xəta olarsa, daxil edilən orijinal mətni saxlayırıq
                result[lang] = text;
            }
        }

        return result;
    }
}