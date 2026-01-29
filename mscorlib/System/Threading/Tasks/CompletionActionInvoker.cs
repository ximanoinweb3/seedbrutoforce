using System;
using System.Security;

namespace System.Threading.Tasks
{
	// Token: 0x02000532 RID: 1330
	internal sealed class CompletionActionInvoker : IThreadPoolWorkItem
	{
		// Token: 0x0600401D RID: 16413 RVA: 0x000EF2A1 File Offset: 0x000ED4A1
		internal CompletionActionInvoker(ITaskCompletionAction action, Task completingTask)
		{
			this.m_action = action;
			this.m_completingTask = completingTask;
		}

		// Token: 0x0600401E RID: 16414 RVA: 0x000EF2B7 File Offset: 0x000ED4B7
		[SecurityCritical]
		public void ExecuteWorkItem()
		{
			this.m_action.Invoke(this.m_completingTask);
		}

		// Token: 0x0600401F RID: 16415 RVA: 0x000EF2CA File Offset: 0x000ED4CA
		[SecurityCritical]
		public void MarkAborted(ThreadAbortException tae)
		{
		}

		// Token: 0x04001A64 RID: 6756
		private readonly ITaskCompletionAction m_action;

		// Token: 0x04001A65 RID: 6757
		private readonly Task m_completingTask;
	}
}
