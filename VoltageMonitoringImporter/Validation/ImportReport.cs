namespace VoltageMonitoringImporter.Validation
{
    public class ImportReport
    {
        public Dictionary<ImportIssue, int> IssuesFound { get; } = new Dictionary<ImportIssue, int>();
        public int TransformersProcessed { get; set; }
        public int TransformersAccepted { get; set; }
        public int ReadingsProcessed { get; set; }
        public int ReadingsAccepted { get; set; }
        public int BatchesWritten { get; set; }
        public int TransformersWritten { get; set; }
        public int ReadingsWritten { get; set; }

        public void AddIssue(ImportIssue issue)
        {
            if (IssuesFound.ContainsKey(issue))
            {
                IssuesFound[issue]++;
            }
            else
            {
                IssuesFound[issue] = 1;
            }
        }
    }
}
