using System;

namespace System.Threading
{
	// Token: 0x0200050C RID: 1292
	internal static class PlatformHelper
	{
		// Token: 0x1700092D RID: 2349
		// (get) Token: 0x06003D99 RID: 15769 RVA: 0x000E4F58 File Offset: 0x000E3158
		internal static int ProcessorCount
		{
			get
			{
				int tickCount = Environment.TickCount;
				int num = PlatformHelper.s_processorCount;
				if (num == 0 || tickCount - PlatformHelper.s_lastProcessorCountRefreshTicks >= 30000)
				{
					num = (PlatformHelper.s_processorCount = Environment.ProcessorCount);
					PlatformHelper.s_lastProcessorCountRefreshTicks = tickCount;
				}
				return num;
			}
		}

		// Token: 0x1700092E RID: 2350
		// (get) Token: 0x06003D9A RID: 15770 RVA: 0x000E4F9D File Offset: 0x000E319D
		internal static bool IsSingleProcessor
		{
			get
			{
				return PlatformHelper.ProcessorCount == 1;
			}
		}

		// Token: 0x040019AB RID: 6571
		private const int PROCESSOR_COUNT_REFRESH_INTERVAL_MS = 30000;

		// Token: 0x040019AC RID: 6572
		private static volatile int s_processorCount;

		// Token: 0x040019AD RID: 6573
		private static volatile int s_lastProcessorCountRefreshTicks;
	}
}
