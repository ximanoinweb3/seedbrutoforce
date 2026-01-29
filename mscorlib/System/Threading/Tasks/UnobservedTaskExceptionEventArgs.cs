using System;

namespace System.Threading.Tasks
{
	// Token: 0x0200054C RID: 1356
	[__DynamicallyInvokable]
	public class UnobservedTaskExceptionEventArgs : EventArgs
	{
		// Token: 0x060040F7 RID: 16631 RVA: 0x000F1AA7 File Offset: 0x000EFCA7
		[__DynamicallyInvokable]
		public UnobservedTaskExceptionEventArgs(AggregateException exception)
		{
			this.m_exception = exception;
		}

		// Token: 0x060040F8 RID: 16632 RVA: 0x000F1AB6 File Offset: 0x000EFCB6
		[__DynamicallyInvokable]
		public void SetObserved()
		{
			this.m_observed = true;
		}

		// Token: 0x170009B9 RID: 2489
		// (get) Token: 0x060040F9 RID: 16633 RVA: 0x000F1ABF File Offset: 0x000EFCBF
		[__DynamicallyInvokable]
		public bool Observed
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_observed;
			}
		}

		// Token: 0x170009BA RID: 2490
		// (get) Token: 0x060040FA RID: 16634 RVA: 0x000F1AC7 File Offset: 0x000EFCC7
		[__DynamicallyInvokable]
		public AggregateException Exception
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_exception;
			}
		}

		// Token: 0x04001ABA RID: 6842
		private AggregateException m_exception;

		// Token: 0x04001ABB RID: 6843
		internal bool m_observed;
	}
}
