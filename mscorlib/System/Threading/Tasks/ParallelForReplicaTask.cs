using System;

namespace System.Threading.Tasks
{
	// Token: 0x02000535 RID: 1333
	internal class ParallelForReplicaTask : Task
	{
		// Token: 0x0600402A RID: 16426 RVA: 0x000EF3CC File Offset: 0x000ED5CC
		internal ParallelForReplicaTask(Action<object> taskReplicaDelegate, object stateObject, Task parentTask, TaskScheduler taskScheduler, TaskCreationOptions creationOptionsForReplica, InternalTaskOptions internalOptionsForReplica) : base(taskReplicaDelegate, stateObject, parentTask, default(CancellationToken), creationOptionsForReplica, internalOptionsForReplica, taskScheduler)
		{
		}

		// Token: 0x170009A7 RID: 2471
		// (get) Token: 0x0600402B RID: 16427 RVA: 0x000EF3F1 File Offset: 0x000ED5F1
		// (set) Token: 0x0600402C RID: 16428 RVA: 0x000EF3F9 File Offset: 0x000ED5F9
		internal override object SavedStateForNextReplica
		{
			get
			{
				return this.m_stateForNextReplica;
			}
			set
			{
				this.m_stateForNextReplica = value;
			}
		}

		// Token: 0x170009A8 RID: 2472
		// (get) Token: 0x0600402D RID: 16429 RVA: 0x000EF402 File Offset: 0x000ED602
		// (set) Token: 0x0600402E RID: 16430 RVA: 0x000EF40A File Offset: 0x000ED60A
		internal override object SavedStateFromPreviousReplica
		{
			get
			{
				return this.m_stateFromPreviousReplica;
			}
			set
			{
				this.m_stateFromPreviousReplica = value;
			}
		}

		// Token: 0x170009A9 RID: 2473
		// (get) Token: 0x0600402F RID: 16431 RVA: 0x000EF413 File Offset: 0x000ED613
		// (set) Token: 0x06004030 RID: 16432 RVA: 0x000EF41B File Offset: 0x000ED61B
		internal override Task HandedOverChildReplica
		{
			get
			{
				return this.m_handedOverChildReplica;
			}
			set
			{
				this.m_handedOverChildReplica = value;
			}
		}

		// Token: 0x04001A68 RID: 6760
		internal object m_stateForNextReplica;

		// Token: 0x04001A69 RID: 6761
		internal object m_stateFromPreviousReplica;

		// Token: 0x04001A6A RID: 6762
		internal Task m_handedOverChildReplica;
	}
}
