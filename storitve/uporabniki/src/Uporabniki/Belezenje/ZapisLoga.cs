namespace Uporabniki.Belezenje;

// Imena polj so dogovorjena s storitvijo logi
public record ZapisLoga(
    string Timestamp,
    string LogType,
    string Url,
    string CorrelationId,
    string Application,
    string Message);
