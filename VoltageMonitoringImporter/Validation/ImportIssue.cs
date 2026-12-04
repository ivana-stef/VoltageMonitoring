namespace VoltageMonitoringImporter.Validation
{
    public enum ImportIssue
    {
        TransformerMissing,
        AssetIdMissingOrInvalid,
        NameMissing,
        HealthMissingOrInvalid ,
        HealthNormalized,
        RegionMissing,
        NoReadings,
        ReadingMissing,
        TimestampInvalid,
        VoltageMissingOrInvalid,
        DuplicatedTransformer,
        DuplicatedReading,
        ConflictingReading,
    }
}