namespace SwissMachine.Automation.Runtime;

public class Sequence
{
    private Thread _thread;
    private readonly Action _action;

    public Sequence(Action action) 
    {
        _action = action ?? throw new ArgumentNullException(nameof(action));
        _thread = new Thread(Run);
    }

    public void Start()
    {
        if (_thread.IsAlive)
            throw new InvalidOperationException("La séquence est déjà en cours d'exécution.");

        
        _thread = new Thread(Run);
        _thread.Start();
    }

    private void Run()
    {
        ModelLocker.LockModel();
        try
        {
            _action?.Invoke();
        }
        finally
        {
            ModelLocker.UnlockModel();
        }
    }
}
