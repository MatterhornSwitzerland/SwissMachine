using System;
using System.Threading;

namespace SwissMachine.Automation.Runtime;

public class CyclicTask
{
    private Thread _thread;
    private readonly ThreadPriority _threadPriority;

    public CyclicTask(Action action, int delayMs, ThreadPriority threadPriority = ThreadPriority.Normal)
    {
        DelayMs = delayMs;
        _threadPriority = threadPriority;
        Action = action;
        _thread = new Thread(Run)
        { 
            Priority = _threadPriority
        };
    }

    #region Properties

    public int DelayMs { get; }
    public bool IsRunning { get; private set; }
    protected Action Action { get; }

    #endregion

    #region Methods

    public void Start()
    {
        if (_thread.IsAlive)
            throw new InvalidOperationException("La séquence est déjà en cours d'exécution.");

        IsRunning = true;
        _thread = new Thread(Run)
        {
            Priority = _threadPriority
        };
        _thread.Start();
    }

    public void Stop()
    {
        IsRunning = false;
    }

    protected void Run()
    {
        while (IsRunning)
        {
            ModelLocker.LockModel();
            Action.Invoke();
            ModelLocker.UnlockModel();
            Thread.Sleep(DelayMs);
        }
    }

    #endregion
}
