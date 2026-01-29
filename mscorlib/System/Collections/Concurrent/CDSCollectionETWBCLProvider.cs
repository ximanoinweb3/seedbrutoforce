using System;
using System.Diagnostics.Tracing;
using System.Runtime.CompilerServices;

namespace System.Collections.Concurrent
{
	// Token: 0x02000480 RID: 1152
	[FriendAccessAllowed]
	[EventSource(Name = "System.Collections.Concurrent.ConcurrentCollectionsEventSource", Guid = "35167F8E-49B2-4b96-AB86-435B59336B5E", LocalizationResources = "mscorlib")]
	internal sealed class CDSCollectionETWBCLProvider : EventSource
	{
		// Token: 0x06003800 RID: 14336 RVA: 0x000D6122 File Offset: 0x000D4322
		private CDSCollectionETWBCLProvider()
		{
		}

		// Token: 0x06003801 RID: 14337 RVA: 0x000D612A File Offset: 0x000D432A
		[Event(1, Level = EventLevel.Warning)]
		public void ConcurrentStack_FastPushFailed(int spinCount)
		{
			if (base.IsEnabled(EventLevel.Warning, EventKeywords.All))
			{
				base.WriteEvent(1, spinCount);
			}
		}

		// Token: 0x06003802 RID: 14338 RVA: 0x000D613F File Offset: 0x000D433F
		[Event(2, Level = EventLevel.Warning)]
		public void ConcurrentStack_FastPopFailed(int spinCount)
		{
			if (base.IsEnabled(EventLevel.Warning, EventKeywords.All))
			{
				base.WriteEvent(2, spinCount);
			}
		}

		// Token: 0x06003803 RID: 14339 RVA: 0x000D6154 File Offset: 0x000D4354
		[Event(3, Level = EventLevel.Warning)]
		public void ConcurrentDictionary_AcquiringAllLocks(int numOfBuckets)
		{
			if (base.IsEnabled(EventLevel.Warning, EventKeywords.All))
			{
				base.WriteEvent(3, numOfBuckets);
			}
		}

		// Token: 0x06003804 RID: 14340 RVA: 0x000D6169 File Offset: 0x000D4369
		[Event(4, Level = EventLevel.Verbose)]
		public void ConcurrentBag_TryTakeSteals()
		{
			if (base.IsEnabled(EventLevel.Verbose, EventKeywords.All))
			{
				base.WriteEvent(4);
			}
		}

		// Token: 0x06003805 RID: 14341 RVA: 0x000D617D File Offset: 0x000D437D
		[Event(5, Level = EventLevel.Verbose)]
		public void ConcurrentBag_TryPeekSteals()
		{
			if (base.IsEnabled(EventLevel.Verbose, EventKeywords.All))
			{
				base.WriteEvent(5);
			}
		}

		// Token: 0x04001859 RID: 6233
		public static CDSCollectionETWBCLProvider Log = new CDSCollectionETWBCLProvider();

		// Token: 0x0400185A RID: 6234
		private const EventKeywords ALL_KEYWORDS = EventKeywords.All;

		// Token: 0x0400185B RID: 6235
		private const int CONCURRENTSTACK_FASTPUSHFAILED_ID = 1;

		// Token: 0x0400185C RID: 6236
		private const int CONCURRENTSTACK_FASTPOPFAILED_ID = 2;

		// Token: 0x0400185D RID: 6237
		private const int CONCURRENTDICTIONARY_ACQUIRINGALLLOCKS_ID = 3;

		// Token: 0x0400185E RID: 6238
		private const int CONCURRENTBAG_TRYTAKESTEALS_ID = 4;

		// Token: 0x0400185F RID: 6239
		private const int CONCURRENTBAG_TRYPEEKSTEALS_ID = 5;
	}
}
