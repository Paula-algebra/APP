namespace Krznaric_AADBDT.Patterns.Observer
{
    public interface IActionSubject
    {
        void Attach(IActionObserver observer);
        void Detach(IActionObserver observer);
        void Notify(string? userId, string operation);
    }
}