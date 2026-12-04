using VoltageMonitoringData.Entities;

namespace VoltageMonitoringImporter.Validation
{
    public record ValidatedTransformer(Transformer Transformer, List<VoltageReading> Readings);
}
