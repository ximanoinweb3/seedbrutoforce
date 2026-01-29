using System;

namespace System.Threading.Tasks
{
	// Token: 0x02000533 RID: 1331
	internal class SystemThreadingTasks_TaskDebugView
	{
		// Token: 0x06004020 RID: 16416 RVA: 0x000EF2CC File Offset: 0x000ED4CC
		public SystemThreadingTasks_TaskDebugView(Task task)
		{
			this.m_task = task;
		}

		// Token: 0x170009A1 RID: 2465
		// (get) Token: 0x06004021 RID: 16417 RVA: 0x000EF2DB File Offset: 0x000ED4DB
		public object AsyncState
		{
			get
			{
				return this.m_task.AsyncState;
			}
		}

		// Token: 0x170009A2 RID: 2466
		// (get) Token: 0x06004022 RID: 16418 RVA: 0x000EF2E8 File Offset: 0x000ED4E8
		public TaskCreationOptions CreationOptions
		{
			get
			{
				return this.m_task.CreationOptions;
			}
		}

		// Token: 0x170009A3 RID: 2467
		// (get) Token: 0x06004023 RID: 16419 RVA: 0x000EF2F5 File Offset: 0x000ED4F5
		public Exception Exception
		{
			get
			{
				return this.m_task.Exception;
			}
		}

		// Token: 0x170009A4 RID: 2468
		// (get) Token: 0x06004024 RID: 16420 RVA: 0x000EF302 File Offset: 0x000ED502
		public int Id
		{
			get
			{
				return this.m_task.Id;
			}
		}

		// Token: 0x170009A5 RID: 2469
		// (get) Token: 0x06004025 RID: 16421 RVA: 0x000EF310 File Offset: 0x000ED510
		public bool CancellationPending
		{
			get
			{
				return this.m_task.Status == TaskStatus.WaitingToRun && this.m_task.CancellationToken.IsCancellationRequested;
			}
		}

		// Token: 0x170009A6 RID: 2470
		// (get) Token: 0x06004026 RID: 16422 RVA: 0x000EF340 File Offset: 0x000ED540
		public TaskStatus Status
		{
			get
			{
				return this.m_task.Status;
			}
		}

		// Token: 0x04001A66 RID: 6758
		private Task m_task;
	}
}
