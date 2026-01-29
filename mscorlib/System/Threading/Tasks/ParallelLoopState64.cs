using System;

namespace System.Threading.Tasks
{
	// Token: 0x0200052A RID: 1322
	internal class ParallelLoopState64 : ParallelLoopState
	{
		// Token: 0x06003F2E RID: 16174 RVA: 0x000EB83C File Offset: 0x000E9A3C
		internal ParallelLoopState64(ParallelLoopStateFlags64 sharedParallelStateFlags) : base(sharedParallelStateFlags)
		{
			this.m_sharedParallelStateFlags = sharedParallelStateFlags;
		}

		// Token: 0x17000973 RID: 2419
		// (get) Token: 0x06003F2F RID: 16175 RVA: 0x000EB84C File Offset: 0x000E9A4C
		// (set) Token: 0x06003F30 RID: 16176 RVA: 0x000EB854 File Offset: 0x000E9A54
		internal long CurrentIteration
		{
			get
			{
				return this.m_currentIteration;
			}
			set
			{
				this.m_currentIteration = value;
			}
		}

		// Token: 0x17000974 RID: 2420
		// (get) Token: 0x06003F31 RID: 16177 RVA: 0x000EB85D File Offset: 0x000E9A5D
		internal override bool InternalShouldExitCurrentIteration
		{
			get
			{
				return this.m_sharedParallelStateFlags.ShouldExitLoop(this.CurrentIteration);
			}
		}

		// Token: 0x17000975 RID: 2421
		// (get) Token: 0x06003F32 RID: 16178 RVA: 0x000EB870 File Offset: 0x000E9A70
		internal override long? InternalLowestBreakIteration
		{
			get
			{
				return this.m_sharedParallelStateFlags.NullableLowestBreakIteration;
			}
		}

		// Token: 0x06003F33 RID: 16179 RVA: 0x000EB87D File Offset: 0x000E9A7D
		internal override void InternalBreak()
		{
			ParallelLoopState.Break(this.CurrentIteration, this.m_sharedParallelStateFlags);
		}

		// Token: 0x04001A26 RID: 6694
		private ParallelLoopStateFlags64 m_sharedParallelStateFlags;

		// Token: 0x04001A27 RID: 6695
		private long m_currentIteration;
	}
}
