using System;

namespace System.Threading.Tasks
{
	// Token: 0x0200053E RID: 1342
	internal sealed class ContinuationResultTaskFromTask<TResult> : Task<!0>
	{
		// Token: 0x0600403F RID: 16447 RVA: 0x000EF860 File Offset: 0x000EDA60
		public ContinuationResultTaskFromTask(Task antecedent, Delegate function, object state, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, ref StackCrawlMark stackMark) : base(function, state, Task.InternalCurrentIfAttached(creationOptions), default(CancellationToken), creationOptions, internalOptions, null)
		{
			this.m_antecedent = antecedent;
			base.PossiblyCaptureContext(ref stackMark);
		}

		// Token: 0x06004040 RID: 16448 RVA: 0x000EF89C File Offset: 0x000EDA9C
		internal override void InnerInvoke()
		{
			Task antecedent = this.m_antecedent;
			this.m_antecedent = null;
			antecedent.NotifyDebuggerOfWaitCompletionIfNecessary();
			Func<Task, TResult> func = this.m_action as Func<Task, !0>;
			if (func != null)
			{
				this.m_result = func(antecedent);
				return;
			}
			Func<Task, object, TResult> func2 = this.m_action as Func<Task, object, !0>;
			if (func2 != null)
			{
				this.m_result = func2(antecedent, this.m_stateObject);
				return;
			}
		}

		// Token: 0x04001A98 RID: 6808
		private Task m_antecedent;
	}
}
