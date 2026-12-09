namespace Krznaric_AADBDT.Patterns.Observer
{
    public class ActionSubject : IActionSubject
    {
        private readonly List<IActionObserver> _observers = new List<IActionObserver>();

        public void Attach(IActionObserver observer)
        {
            _observers.Add(observer);
        }

        public void Detach(IActionObserver observer)
        {
            _observers.Remove(observer);
        }

        public void Notify(string? userId, string operation)
        {
            foreach (var observer in _observers)
            {
                observer.Update(userId, operation);
            }
        }
    }
}