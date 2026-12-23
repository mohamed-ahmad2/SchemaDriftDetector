using Microsoft.Extensions.Hosting;
using SchemaDriftDetector.Middleware;

namespace SchemaDriftDetector.Detection
{
    public class JobWorker : BackgroundService
    {
        private readonly JobQueue _jobQueue;

        public JobWorker(JobQueue jobQueue) => _jobQueue = jobQueue;

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var consumers = Enumerable.Range(0, 5).Select(_ => ProcessQueueAsync(stoppingToken));
            await Task.WhenAll(consumers);
        }

        private async Task ProcessQueueAsync(CancellationToken cancellationToken)
        {
            await foreach (var job in _jobQueue.ReadAll())
            {
                try
                {
                    await ProcessJobAsync(
                        job,
                        cancellationToken);
                }
                catch (OperationCanceledException)
                    when (cancellationToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    break;
                }
            }
        }

        private async Task ProcessJobAsync(SchemaJob job ,CancellationToken cancellationToken) { }
    }
}
