using System;
using System.Security;

namespace System.Threading.Tasks
{
	// Token: 0x02000541 RID: 1345
	internal abstract class TaskContinuation
	{
		// Token: 0x06004045 RID: 16453
		internal abstract void Run(Task completedTask, bool bCanInlineContinuationTask);

		// Token: 0x06004046 RID: 16454 RVA: 0x000EFA34 File Offset: 0x000EDC34
		[SecuritySafeCritical]
		protected static void InlineIfPossibleOrElseQueue(Task task, bool needsProtection)
		{
			if (needsProtection)
			{
				if (!task.MarkStarted())
				{
					return;
				}
			}
			else
			{
				task.m_stateFlags |= 65536;
			}
			try
			{
				if (!task.m_taskScheduler.TryRunInline(task, false))
				{
					task.m_taskScheduler.InternalQueueTask(task);
				}
			}
			catch (Exception ex)
			{
				if (!(ex is ThreadAbortException) || (task.m_stateFlags & 134217728) == 0)
				{
					TaskSchedulerException exceptionObject = new TaskSchedulerException(ex);
					task.AddException(exceptionObject);
					task.Finish(false);
				}
			}
		}

		// Token: 0x06004047 RID: 16455
		internal abstract Delegate[] GetDelegateContinuationsForDebugger();
	}
}
