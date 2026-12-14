namespace SchemaDriftDetector.Middleware
{
    public class SchemaJob
    {
        public string EndpointKey { get; set; } = string.Empty;

        public string Json { get; set; } = string.Empty;

        public DateTimeOffset CapturedAt { get; set; }

        public string? IntentionalChangeReason { get; set; }

        public SchemaJob(string endpointKey, string json, DateTimeOffset capturedAt, string? intentionalChangeReason)
        {
            EndpointKey = endpointKey;
            Json = json;
            CapturedAt = capturedAt;
            IntentionalChangeReason = intentionalChangeReason;
        }
    }
}
