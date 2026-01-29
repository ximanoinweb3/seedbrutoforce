using System;
using System.Collections.Generic;
using System.Security;

namespace System.Threading.Tasks
{
	// Token: 0x0200054B RID: 1355
	internal sealed class SynchronizationContextTaskScheduler : TaskScheduler
	{
		// Token: 0x060040F0 RID: 16624 RVA: 0x000F1A14 File Offset: 0x000EFC14
		internal SynchronizationContextTaskScheduler()
		{
			SynchronizationContext synchronizationContext = SynchronizationContext.Current;
			if (synchronizationContext == null)
			{
				throw new InvalidOperationException(Environment.GetResourceString("TaskScheduler_FromCurrentSynchronizationContext_NoCurrent"));
			}
			this.m_synchronizationContext = synchronizationContext;
		}

		// Token: 0x060040F1 RID: 16625 RVA: 0x000F1A47 File Offset: 0x000EFC47
		[SecurityCritical]
		protected internal override void QueueTask(Task task)
		{
			this.m_synchronizationContext.Post(SynchronizationContextTaskScheduler.s_postCallback, task);
		}

		// Token: 0x060040F2 RID: 16626 RVA: 0x000F1A5A File Offset: 0x000EFC5A
		[SecurityCritical]
		protected override bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued)
		{
			return SynchronizationContext.Current == this.m_synchronizationContext && base.TryExecuteTask(task);
		}

		// Token: 0x060040F3 RID: 16627 RVA: 0x000F1A72 File Offset: 0x000EFC72
		[SecurityCritical]
		protected override IEnumerable<Task> GetScheduledTasks()
		{
			return null;
		}

		// Token: 0x170009B8 RID: 2488
		// (get) Token: 0x060040F4 RID: 16628 RVA: 0x000F1A75 File Offset: 0x000EFC75
		public override int MaximumConcurrencyLevel
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x060040F5 RID: 16629 RVA: 0x000F1A78 File Offset: 0x000EFC78
		private static void PostCallback(object obj)
		{
			Task task = (Task)obj;
			task.ExecuteEntry(true);
		}

		// Token: 0x04001AB8 RID: 6840
		private SynchronizationContext m_synchronizationContext;

		// Token: 0x04001AB9 RID: 6841
		private static SendOrPostCallback s_postCallback = new SendOrPostCallback(SynchronizationContextTaskScheduler.PostCallback);
	}
}
