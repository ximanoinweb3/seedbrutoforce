using System;
using System.Security;

namespace System.Threading
{
	// Token: 0x020004EF RID: 1263
	internal sealed class ThreadPoolWorkQueueThreadLocals
	{
		// Token: 0x06003CA1 RID: 15521 RVA: 0x000E274E File Offset: 0x000E094E
		public ThreadPoolWorkQueueThreadLocals(ThreadPoolWorkQueue tpq)
		{
			this.workQueue = tpq;
			this.workStealingQueue = new ThreadPoolWorkQueue.WorkStealingQueue();
			ThreadPoolWorkQueue.allThreadQueues.Add(this.workStealingQueue);
		}

		// Token: 0x06003CA2 RID: 15522 RVA: 0x000E2790 File Offset: 0x000E0990
		[SecurityCritical]
		private void CleanUp()
		{
			if (this.workStealingQueue != null)
			{
				if (this.workQueue != null)
				{
					bool flag = false;
					while (!flag)
					{
						try
						{
						}
						finally
						{
							IThreadPoolWorkItem callback = null;
							if (this.workStealingQueue.LocalPop(out callback))
							{
								this.workQueue.Enqueue(callback, true);
							}
							else
							{
								flag = true;
							}
						}
					}
				}
				ThreadPoolWorkQueue.allThreadQueues.Remove(this.workStealingQueue);
			}
		}

		// Token: 0x06003CA3 RID: 15523 RVA: 0x000E27FC File Offset: 0x000E09FC
		[SecuritySafeCritical]
		~ThreadPoolWorkQueueThreadLocals()
		{
			if (!Environment.HasShutdownStarted && !AppDomain.CurrentDomain.IsFinalizingForUnload())
			{
				this.CleanUp();
			}
		}

		// Token: 0x04001950 RID: 6480
		[ThreadStatic]
		[SecurityCritical]
		public static ThreadPoolWorkQueueThreadLocals threadLocals;

		// Token: 0x04001951 RID: 6481
		public readonly ThreadPoolWorkQueue workQueue;

		// Token: 0x04001952 RID: 6482
		public readonly ThreadPoolWorkQueue.WorkStealingQueue workStealingQueue;

		// Token: 0x04001953 RID: 6483
		public readonly Random random = new Random(Thread.CurrentThread.ManagedThreadId);
	}
}
