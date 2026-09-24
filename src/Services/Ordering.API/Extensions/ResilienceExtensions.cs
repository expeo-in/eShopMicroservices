using Grpc.Core;
using Polly;
using Polly.CircuitBreaker;
using Polly.Retry;

namespace Ordering.API.Extensions
{
    public static class ResilienceExtensions
    {
        public static IServiceCollection AddCustomResiliencePipelines(this IServiceCollection services)
        {
            // Register a clean, non-generic Polly pipeline in the DI container
            services.AddResiliencePipeline("catalog-grpc-pipeline", (pipelineBuilder, context) =>
            {
                pipelineBuilder.AddRetry(new RetryStrategyOptions
                {
                    MaxRetryAttempts = 3,
                    BackoffType = DelayBackoffType.Exponential,
                    UseJitter = true,
                    Delay = TimeSpan.FromSeconds(1),

                    ShouldHandle = new PredicateBuilder()
                        .Handle<RpcException>(ex =>
                            ex.StatusCode == StatusCode.Unavailable ||
                            ex.StatusCode == StatusCode.DeadlineExceeded ||
                            ex.StatusCode == StatusCode.Internal)
                        .Handle<Exception>(),

                    OnRetry = args =>
                    {
                        // Your working console log / breakpoint hook
                        Console.WriteLine($"⚠️ [Polly Manual Intercept] Attempt #{args.AttemptNumber + 1}. Reason: {args.Outcome.Exception?.Message}");
                        return ValueTask.CompletedTask;
                    }
                });

                pipelineBuilder.AddCircuitBreaker(new CircuitBreakerStrategyOptions
                {
                    ShouldHandle = new PredicateBuilder().Handle<Exception>(),
                    FailureRatio = 0.5, // Trip circuit if 50% of requests fail within the active window
                    SamplingDuration = TimeSpan.FromSeconds(10), // Monitor window span
                    MinimumThroughput = 2, // Must have at least 4 requests inside window to start calculations
                    BreakDuration = TimeSpan.FromSeconds(15), // How long the circuit stays OPEN before checking recovery
                    OnOpened = args =>
                    {
                        Console.WriteLine($"🛑 [Circuit Breaker Open] -> The Catalog gRPC circuit has tripped open! Requests are now blocked. Break duration: #{args.BreakDuration.TotalSeconds}s");
                        return ValueTask.CompletedTask;
                    },
                    OnClosed = _ =>
                    {
                        Console.WriteLine("💚 [Circuit Breaker Closed] -> The Catalog gRPC circuit has successfully healed and closed.");
                        return ValueTask.CompletedTask;
                    },
                    OnHalfOpened = _ =>
                    {
                        Console.WriteLine("⚠️ [Circuit Breaker Half-Open] -> Verifying health of Catalog gRPC with experimental trial traffic...");
                        return ValueTask.CompletedTask;
                    }
                });
            });


            return services;
        }
    }
}
