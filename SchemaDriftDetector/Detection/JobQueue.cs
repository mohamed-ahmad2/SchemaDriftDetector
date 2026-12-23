using SchemaDriftDetector.Middleware;
using System.Threading.Channels;

namespace SchemaDriftDetector.Detection
{
    public class JobQueue
    {
        private readonly Channel<SchemaJob> _channel;

        public JobQueue()
        {
            _channel = Channel.CreateBounded<SchemaJob>(new BoundedChannelOptions(100)
            {
                FullMode = BoundedChannelFullMode.Wait,
                SingleWriter = false,
                SingleReader = false,
                AllowSynchronousContinuations = false,
            });
        }

        public async ValueTask EnqueueJob(SchemaJob job) =>
            await _channel.Writer.WriteAsync(job);

        public IAsyncEnumerable<SchemaJob> ReadAll() => _channel.Reader.ReadAllAsync();
    }
}
