using System;

namespace System.Text
{
	// Token: 0x02000A2C RID: 2604
	internal static class StringBuilderCache
	{
		// Token: 0x0600660D RID: 26125 RVA: 0x00157718 File Offset: 0x00155918
		public static StringBuilder Acquire(int capacity = 16)
		{
			if (capacity <= 360)
			{
				StringBuilder cachedInstance = StringBuilderCache.CachedInstance;
				if (cachedInstance != null && capacity <= cachedInstance.Capacity)
				{
					StringBuilderCache.CachedInstance = null;
					cachedInstance.Clear();
					return cachedInstance;
				}
			}
			return new StringBuilder(capacity);
		}

		// Token: 0x0600660E RID: 26126 RVA: 0x00157754 File Offset: 0x00155954
		public static void Release(StringBuilder sb)
		{
			if (sb.Capacity <= 360)
			{
				StringBuilderCache.CachedInstance = sb;
			}
		}

		// Token: 0x0600660F RID: 26127 RVA: 0x0015776C File Offset: 0x0015596C
		public static string GetStringAndRelease(StringBuilder sb)
		{
			string result = sb.ToString();
			StringBuilderCache.Release(sb);
			return result;
		}

		// Token: 0x04002D6C RID: 11628
		internal const int MAX_BUILDER_SIZE = 360;

		// Token: 0x04002D6D RID: 11629
		[ThreadStatic]
		private static StringBuilder CachedInstance;
	}
}
