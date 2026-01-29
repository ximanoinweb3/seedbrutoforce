using System;

namespace System.Threading.Tasks
{
	// Token: 0x0200052E RID: 1326
	[__DynamicallyInvokable]
	public struct ParallelLoopResult
	{
		// Token: 0x1700097B RID: 2427
		// (get) Token: 0x06003F46 RID: 16198 RVA: 0x000EBB55 File Offset: 0x000E9D55
		[__DynamicallyInvokable]
		public bool IsCompleted
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_completed;
			}
		}

		// Token: 0x1700097C RID: 2428
		// (get) Token: 0x06003F47 RID: 16199 RVA: 0x000EBB5D File Offset: 0x000E9D5D
		[__DynamicallyInvokable]
		public long? LowestBreakIteration
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_lowestBreakIteration;
			}
		}

		// Token: 0x04001A30 RID: 6704
		internal bool m_completed;

		// Token: 0x04001A31 RID: 6705
		internal long? m_lowestBreakIteration;
	}
}
