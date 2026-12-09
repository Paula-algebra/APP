namespace Krznaric_AADBDT.Patterns.Observer
{
    public interface IActionObserver
    {
        void Update(string? userId, string operation);
    }
}