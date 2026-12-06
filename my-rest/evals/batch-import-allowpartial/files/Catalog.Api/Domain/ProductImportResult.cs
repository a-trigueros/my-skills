namespace Catalog.Api.Domain;

public sealed record ProductImportResult(int ImportedCount, int SkippedLines);
