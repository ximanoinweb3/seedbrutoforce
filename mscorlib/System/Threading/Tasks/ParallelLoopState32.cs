using System;

namespace System.Threading.Tasks
{
	// Token: 0x02000529 RID: 1321
	internal class ParallelLoopState32 : ParallelLoopState
	{
		// Token: 0x06003F28 RID: 16168 RVA: 0x000EB7E8 File Offset: 0x000E99E8
		internal ParallelLoopState32(ParallelLoopStateFlags32 sharedParallelStateFlags) : base(sharedParallelStateFlags)
		{
			this.m_sharedParallelStateFlags = sharedParallelStateFlags;
		}

		// Token: 0x17000970 RID: 2416
		// (get) Token: 0x06003F29 RID: 16169 RVA: 0x000EB7F8 File Offset: 0x000E99F8
		// (set) Token: 0x06003F2A RID: 16170 RVA: 0x000EB800 File Offset: 0x000E9A00
		internal int CurrentIteration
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

		// Token: 0x17000971 RID: 2417
		// (get) Token: 0x06003F2B RID: 16171 RVA: 0x000EB809 File Offset: 0x000E9A09
		internal override bool InternalShouldExitCurrentIteration
		{
			get
			{
				return this.m_sharedParallelStateFlags.ShouldExitLoop(this.CurrentIteration);
			}
		}

		// Token: 0x17000972 RID: 2418
		// (get) Token: 0x06003F2C RID: 16172 RVA: 0x000EB81C File Offset: 0x000E9A1C
		internal override long? InternalLowestBreakIteration
		{
			get
			{
				return this.m_sharedParallelStateFlags.NullableLowestBreakIteration;
			}
		}

		// Token: 0x06003F2D RID: 16173 RVA: 0x000EB829 File Offset: 0x000E9A29
		internal override void InternalBreak()
		{
			ParallelLoopState.Break(this.CurrentIteration, this.m_sharedParallelStateFlags);
		}

		// Token: 0x04001A24 RID: 6692
		private ParallelLoopStateFlags32 m_sharedParallelStateFlags;

		// Token: 0x04001A25 RID: 6693
		private int m_currentIteration;
	}
}
