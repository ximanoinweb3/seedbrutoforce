using System;

namespace System.Threading.Tasks
{
	// Token: 0x02000523 RID: 1315
	[__DynamicallyInvokable]
	public class ParallelOptions
	{
		// Token: 0x06003EE4 RID: 16100 RVA: 0x000E97F5 File Offset: 0x000E79F5
		[__DynamicallyInvokable]
		public ParallelOptions()
		{
			this.m_scheduler = TaskScheduler.Default;
			this.m_maxDegreeOfParallelism = -1;
			this.m_cancellationToken = CancellationToken.None;
		}

		// Token: 0x17000965 RID: 2405
		// (get) Token: 0x06003EE5 RID: 16101 RVA: 0x000E981A File Offset: 0x000E7A1A
		// (set) Token: 0x06003EE6 RID: 16102 RVA: 0x000E9822 File Offset: 0x000E7A22
		[__DynamicallyInvokable]
		public TaskScheduler TaskScheduler
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_scheduler;
			}
			[__DynamicallyInvokable]
			set
			{
				this.m_scheduler = value;
			}
		}

		// Token: 0x17000966 RID: 2406
		// (get) Token: 0x06003EE7 RID: 16103 RVA: 0x000E982B File Offset: 0x000E7A2B
		internal TaskScheduler EffectiveTaskScheduler
		{
			get
			{
				if (this.m_scheduler == null)
				{
					return TaskScheduler.Current;
				}
				return this.m_scheduler;
			}
		}

		// Token: 0x17000967 RID: 2407
		// (get) Token: 0x06003EE8 RID: 16104 RVA: 0x000E9841 File Offset: 0x000E7A41
		// (set) Token: 0x06003EE9 RID: 16105 RVA: 0x000E9849 File Offset: 0x000E7A49
		[__DynamicallyInvokable]
		public int MaxDegreeOfParallelism
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_maxDegreeOfParallelism;
			}
			[__DynamicallyInvokable]
			set
			{
				if (value == 0 || value < -1)
				{
					throw new ArgumentOutOfRangeException("MaxDegreeOfParallelism");
				}
				this.m_maxDegreeOfParallelism = value;
			}
		}

		// Token: 0x17000968 RID: 2408
		// (get) Token: 0x06003EEA RID: 16106 RVA: 0x000E9864 File Offset: 0x000E7A64
		// (set) Token: 0x06003EEB RID: 16107 RVA: 0x000E986C File Offset: 0x000E7A6C
		[__DynamicallyInvokable]
		public CancellationToken CancellationToken
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_cancellationToken;
			}
			[__DynamicallyInvokable]
			set
			{
				this.m_cancellationToken = value;
			}
		}

		// Token: 0x17000969 RID: 2409
		// (get) Token: 0x06003EEC RID: 16108 RVA: 0x000E9878 File Offset: 0x000E7A78
		internal int EffectiveMaxConcurrencyLevel
		{
			get
			{
				int num = this.MaxDegreeOfParallelism;
				int maximumConcurrencyLevel = this.EffectiveTaskScheduler.MaximumConcurrencyLevel;
				if (maximumConcurrencyLevel > 0 && maximumConcurrencyLevel != 2147483647)
				{
					num = ((num == -1) ? maximumConcurrencyLevel : Math.Min(maximumConcurrencyLevel, num));
				}
				return num;
			}
		}

		// Token: 0x04001A0F RID: 6671
		private TaskScheduler m_scheduler;

		// Token: 0x04001A10 RID: 6672
		private int m_maxDegreeOfParallelism;

		// Token: 0x04001A11 RID: 6673
		private CancellationToken m_cancellationToken;
	}
}
