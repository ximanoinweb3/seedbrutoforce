using System;

namespace System.Threading.Tasks
{
	// Token: 0x0200053D RID: 1341
	internal sealed class ContinuationTaskFromTask : Task
	{
		// Token: 0x0600403D RID: 16445 RVA: 0x000EF7CC File Offset: 0x000ED9CC
		public ContinuationTaskFromTask(Task antecedent, Delegate action, object state, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, ref StackCrawlMark stackMark) : base(action, state, Task.InternalCurrentIfAttached(creationOptions), default(CancellationToken), creationOptions, internalOptions, null)
		{
			this.m_antecedent = antecedent;
			base.PossiblyCaptureContext(ref stackMark);
		}

		// Token: 0x0600403E RID: 16446 RVA: 0x000EF808 File Offset: 0x000EDA08
		internal override void InnerInvoke()
		{
			Task antecedent = this.m_antecedent;
			this.m_antecedent = null;
			antecedent.NotifyDebuggerOfWaitCompletionIfNecessary();
			Action<Task> action = this.m_action as Action<Task>;
			if (action != null)
			{
				action(antecedent);
				return;
			}
			Action<Task, object> action2 = this.m_action as Action<Task, object>;
			if (action2 != null)
			{
				action2(antecedent, this.m_stateObject);
				return;
			}
		}

		// Token: 0x04001A97 RID: 6807
		private Task m_antecedent;
	}
}
