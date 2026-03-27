namespace SwissMachine.Automation.Runtime;

public class Wait
{
    public static void Until(Func<bool> condition, Action? action = null)
    {
        do
        {
            if (action is not null)
                action();

            SleepTick();
        } while (!condition());
    }

    public static bool Timeout(Func<bool> condition, double timeoutMilliseconds, Action? action = null)
    {
        DateTime startDateTime = DateTime.Now;
        bool timeout = false;
        do
        {
            if (action is not null)
                action();

            ModelLocker.UnlockModel();
            Sleep1Ms();

            if ((DateTime.Now - startDateTime).Milliseconds > timeoutMilliseconds)
                timeout = true;

            ModelLocker.LockModel();
        } while (!(condition() || timeout));

        return timeout;
    }

    public static void SleepTick()
    {
        ModelLocker.UnlockModel();
        Sleep1Ms();
        ModelLocker.LockModel();
    }

    public static void Sleep1Ms()
    {
        Thread.Sleep(1);
    }
}
