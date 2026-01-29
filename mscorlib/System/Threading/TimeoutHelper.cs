using System;

namespace System.Threading
{
	// Token: 0x0200050D RID: 1293
	internal static class TimeoutHelper
	{
		// Token: 0x06003D9B RID: 15771 RVA: 0x000E4FA7 File Offset: 0x000E31A7
		public static uint GetTime()
		{
			return (uint)Environment.TickCount;
		}

		// Token: 0x06003D9C RID: 15772 RVA: 0x000E4FB0 File Offset: 0x000E31B0
		public static int UpdateTimeOut(uint startTime, int originalWaitMillisecondsTimeout)
		{
			uint num = TimeoutHelper.GetTime() - startTime;
			if (num > 2147483647U)
			{
				return 0;
			}
			int num2 = originalWaitMillisecondsTimeout - (int)num;
			if (num2 <= 0)
			{
				return 0;
			}
			return num2;
		}
	}
}
