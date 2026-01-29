using System;

namespace System.Threading.Tasks
{
	// Token: 0x02000520 RID: 1312
	internal class SystemThreadingTasks_FutureDebugView<TResult>
	{
		// Token: 0x06003EA1 RID: 16033 RVA: 0x000E856B File Offset: 0x000E676B
		public SystemThreadingTasks_FutureDebugView(Task<TResult> task)
		{
			this.m_task = task;
		}

		// Token: 0x17000959 RID: 2393
		// (get) Token: 0x06003EA2 RID: 16034 RVA: 0x000E857C File Offset: 0x000E677C
		public TResult Result
		{
			get
			{
				if (this.m_task.Status != TaskStatus.RanToCompletion)
				{
					return default(!0);
				}
				return this.m_task.Result;
			}
		}

		// Token: 0x1700095A RID: 2394
		// (get) Token: 0x06003EA3 RID: 16035 RVA: 0x000E85AC File Offset: 0x000E67AC
		public object AsyncState
		{
			get
			{
				return this.m_task.AsyncState;
			}
		}

		// Token: 0x1700095B RID: 2395
		// (get) Token: 0x06003EA4 RID: 16036 RVA: 0x000E85B9 File Offset: 0x000E67B9
		public TaskCreationOptions CreationOptions
		{
			get
			{
				return this.m_task.CreationOptions;
			}
		}

		// Token: 0x1700095C RID: 2396
		// (get) Token: 0x06003EA5 RID: 16037 RVA: 0x000E85C6 File Offset: 0x000E67C6
		public Exception Exception
		{
			get
			{
				return this.m_task.Exception;
			}
		}

		// Token: 0x1700095D RID: 2397
		// (get) Token: 0x06003EA6 RID: 16038 RVA: 0x000E85D3 File Offset: 0x000E67D3
		public int Id
		{
			get
			{
				return this.m_task.Id;
			}
		}

		// Token: 0x1700095E RID: 2398
		// (get) Token: 0x06003EA7 RID: 16039 RVA: 0x000E85E0 File Offset: 0x000E67E0
		public bool CancellationPending
		{
			get
			{
				return this.m_task.Status == TaskStatus.WaitingToRun && this.m_task.CancellationToken.IsCancellationRequested;
			}
		}

		// Token: 0x1700095F RID: 2399
		// (get) Token: 0x06003EA8 RID: 16040 RVA: 0x000E8610 File Offset: 0x000E6810
		public TaskStatus Status
		{
			get
			{
				return this.m_task.Status;
			}
		}

		// Token: 0x04001A06 RID: 6662
		private Task<TResult> m_task;
	}
}
