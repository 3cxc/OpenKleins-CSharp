using System.Collections.Concurrent;

namespace OpenKleins.Patcher.Modules
{
    /// <summary>
    /// 把后台任务投递到 Unity 主线程执行
    /// </summary>
    internal static class MainThreadDispatcher
    {
        private static readonly ConcurrentQueue<Action> Queue = new ConcurrentQueue<Action>();
        private static IPatcherLog? log;
        private static volatile bool running;
        private static int started;

        public static bool IsRunning
        {
            get { return running; }
        }

        public static bool Start(IPatcherLog logger)
        {
            log = logger;
            if (Interlocked.Exchange(ref started, 1) != 0)
            {
                return running;
            }

            running = true;
            if (QueuePump())
            {
                return true;
            }

            running = false;
            Interlocked.Exchange(ref started, 0);
            return false;
        }

        public static void Stop()
        {
            running = false;
            Interlocked.Exchange(ref started, 0);
        }

        public static bool Post(Action action)
        {
            if (!running || action == null)
            {
                return false;
            }

            Queue.Enqueue(action);
            return true;
        }

        private static bool QueuePump()
        {
            try
            {
                Loom.QueueOnMainThread(
                    DelegateSupport.ConvertDelegate<Il2CppSystem.Action>(Pump));
                return true;
            }
            catch (Exception ex)
            {
                log?.Warn($"[MainThread] dispatcher start failed: {LogFields.Err(ex)}.");
                return false;
            }
        }

        private static void Pump()
        {
            if (!running)
            {
                return;
            }

            while (Queue.TryDequeue(out var action))
            {
                try
                {
                    action();
                }
                catch (Exception ex)
                {
                    log?.Error($"[MainThread] action failed: {LogFields.Err(ex)}", ex);
                }
            }

            if (running && !QueuePump())
            {
                running = false;
            }
        }
    }
}
