using System;
using System.Runtime.Serialization;

namespace System.Threading.Tasks
{
	// Token: 0x02000546 RID: 1350
	[__DynamicallyInvokable]
	[Serializable]
	public class TaskCanceledException : OperationCanceledException
	{
		// Token: 0x06004063 RID: 16483 RVA: 0x000F0220 File Offset: 0x000EE420
		[__DynamicallyInvokable]
		public TaskCanceledException() : base(Environment.GetResourceString("TaskCanceledException_ctor_DefaultMessage"))
		{
		}

		// Token: 0x06004064 RID: 16484 RVA: 0x000F0232 File Offset: 0x000EE432
		[__DynamicallyInvokable]
		public TaskCanceledException(string message) : base(message)
		{
		}

		// Token: 0x06004065 RID: 16485 RVA: 0x000F023B File Offset: 0x000EE43B
		[__DynamicallyInvokable]
		public TaskCanceledException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06004066 RID: 16486 RVA: 0x000F0248 File Offset: 0x000EE448
		[__DynamicallyInvokable]
		public TaskCanceledException(Task task) : base(Environment.GetResourceString("TaskCanceledException_ctor_DefaultMessage"), (task != null) ? task.CancellationToken : default(CancellationToken))
		{
			this.m_canceledTask = task;
		}

		// Token: 0x06004067 RID: 16487 RVA: 0x000F0280 File Offset: 0x000EE480
		protected TaskCanceledException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x170009AB RID: 2475
		// (get) Token: 0x06004068 RID: 16488 RVA: 0x000F028A File Offset: 0x000EE48A
		[__DynamicallyInvokable]
		public Task Task
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_canceledTask;
			}
		}

		// Token: 0x04001AA6 RID: 6822
		[NonSerialized]
		private Task m_canceledTask;
	}
}
