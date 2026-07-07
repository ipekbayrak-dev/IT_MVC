namespace IT_Library.Services
{
    // LIFETIME: Singleton
    // One single instance is created and shared across the ENTIRE application lifetime.
    // Every controller, every request, every user hits the SAME object.
    // Perfect for shared state like a global counter, a cache, or a configuration store.
    //
    // WARNING: Because it is shared, you must be careful with thread safety
    // in production code. Here we use Interlocked.Increment for safety.
    public class VisitCounterService : IVisitCounterService
    {
        private int _count = 0;

        public int Increment() => Interlocked.Increment(ref _count);

        public int Count => _count;
    }
}
