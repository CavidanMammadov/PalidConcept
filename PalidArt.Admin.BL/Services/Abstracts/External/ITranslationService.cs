namespace PalidArt.Admin.BL.Services.Abstracts.External;
public interface ITranslationService
{
    Task<Dictionary<string, string>> TranslateTextAsync(
        string text,
        string sourceLang = "az",
        string[]? targetLangs = null);
}