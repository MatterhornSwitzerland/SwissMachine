namespace SwissMachine.Automation.Runtime;

public class ModelLocker
{
    private static readonly object _lock = new();
    private ModelLocker(){ }

    public static ModelLocker Instance => _instance ??= new ModelLocker();
    private static ModelLocker? _instance;

    public static object Lock => _lock;

    public static void LockModel()
    {
        Monitor.Enter(_lock);
    }

    public static void UnlockModel()
    {
        Monitor.Exit(_lock);
    }
}
