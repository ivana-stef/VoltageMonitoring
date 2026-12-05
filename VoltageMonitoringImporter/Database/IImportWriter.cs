using VoltageMonitoringImporter.Validation;

namespace VoltageMonitoringImporter.Database
{
    public record WriteResult(int TransformersInsertedOrUpdated, int ReadingsInserted);

    public interface IImportWriter
    {
        Task PrepareAsync(CancellationToken cancellationToken);

        Task<WriteResult> WriteBatchAsync(IReadOnlyList<ValidatedTransformer> batch, CancellationToken cancellationToken);
    }
}
