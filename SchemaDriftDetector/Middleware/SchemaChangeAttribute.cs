namespace SchemaDriftDetector.Middleware
{
    [AttributeUsage(AttributeTargets.Method)]
    public class SchemaChangeAttribute : Attribute
    {
        public string Reason { get; }

        public SchemaChangeAttribute(string reason)
        {
            Reason = reason;
        }
    }
}
