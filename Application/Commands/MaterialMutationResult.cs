namespace Back_end_clases.Application.Commands;

public enum MaterialMutationStatus
{
    Ok,
    NotFound,
    Forbidden
}

/// <summary>
/// Resultado de mutaciones sobre materiales. Las keys de R2 que regresan las
/// mutaciones corresponden a archivos reemplazados que ya pueden borrarse del bucket.
/// </summary>
public record MaterialMutationResult(
    MaterialMutationStatus Status,
    string? ReplacedArchivoR2Key = null,
    string? ReplacedThumbnailR2Key = null);
