namespace IT_Library.Services
{
    // The interface for our visit counter.
    // Keeping it behind an interface means we could swap the implementation
    // (e.g. store the count in Redis) without touching any controller.
    public interface IVisitCounterService
    {
        int Increment();
        int Count { get; }
    }
}
