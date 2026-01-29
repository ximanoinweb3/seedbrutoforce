using System;
using System.Diagnostics.Tracing;
using System.Security;

namespace System.Threading
{
	// Token: 0x020004E2 RID: 1250
	[EventSource(Name = "Microsoft-DotNETRuntime-PinnableBufferCache")]
	internal sealed class PinnableBufferCacheEventSource : EventSource
	{
		// Token: 0x06003BB1 RID: 15281 RVA: 0x000E11A0 File Offset: 0x000DF3A0
		[Event(1, Level = EventLevel.Verbose)]
		public void DebugMessage(string message)
		{
			if (base.IsEnabled())
			{
				base.WriteEvent(1, message);
			}
		}

		// Token: 0x06003BB2 RID: 15282 RVA: 0x000E11B2 File Offset: 0x000DF3B2
		[Event(2, Level = EventLevel.Verbose)]
		public void DebugMessage1(string message, long value)
		{
			if (base.IsEnabled())
			{
				base.WriteEvent(2, message, value);
			}
		}

		// Token: 0x06003BB3 RID: 15283 RVA: 0x000E11C5 File Offset: 0x000DF3C5
		[Event(3, Level = EventLevel.Verbose)]
		public void DebugMessage2(string message, long value1, long value2)
		{
			if (base.IsEnabled())
			{
				base.WriteEvent(3, new object[]
				{
					message,
					value1,
					value2
				});
			}
		}

		// Token: 0x06003BB4 RID: 15284 RVA: 0x000E11F2 File Offset: 0x000DF3F2
		[Event(18, Level = EventLevel.Verbose)]
		public void DebugMessage3(string message, long value1, long value2, long value3)
		{
			if (base.IsEnabled())
			{
				base.WriteEvent(18, new object[]
				{
					message,
					value1,
					value2,
					value3
				});
			}
		}

		// Token: 0x06003BB5 RID: 15285 RVA: 0x000E122A File Offset: 0x000DF42A
		[Event(4)]
		public void Create(string cacheName)
		{
			if (base.IsEnabled())
			{
				base.WriteEvent(4, cacheName);
			}
		}

		// Token: 0x06003BB6 RID: 15286 RVA: 0x000E123C File Offset: 0x000DF43C
		[Event(5, Level = EventLevel.Verbose)]
		public void AllocateBuffer(string cacheName, ulong objectId, int objectHash, int objectGen, int freeCountAfter)
		{
			if (base.IsEnabled())
			{
				base.WriteEvent(5, new object[]
				{
					cacheName,
					objectId,
					objectHash,
					objectGen,
					freeCountAfter
				});
			}
		}

		// Token: 0x06003BB7 RID: 15287 RVA: 0x000E1288 File Offset: 0x000DF488
		[Event(6)]
		public void AllocateBufferFromNotGen2(string cacheName, int notGen2CountAfter)
		{
			if (base.IsEnabled())
			{
				base.WriteEvent(6, cacheName, notGen2CountAfter);
			}
		}

		// Token: 0x06003BB8 RID: 15288 RVA: 0x000E129B File Offset: 0x000DF49B
		[Event(7)]
		public void AllocateBufferCreatingNewBuffers(string cacheName, int totalBuffsBefore, int objectCount)
		{
			if (base.IsEnabled())
			{
				base.WriteEvent(7, cacheName, totalBuffsBefore, objectCount);
			}
		}

		// Token: 0x06003BB9 RID: 15289 RVA: 0x000E12AF File Offset: 0x000DF4AF
		[Event(8)]
		public void AllocateBufferAged(string cacheName, int agedCount)
		{
			if (base.IsEnabled())
			{
				base.WriteEvent(8, cacheName, agedCount);
			}
		}

		// Token: 0x06003BBA RID: 15290 RVA: 0x000E12C2 File Offset: 0x000DF4C2
		[Event(9)]
		public void AllocateBufferFreeListEmpty(string cacheName, int notGen2CountBefore)
		{
			if (base.IsEnabled())
			{
				base.WriteEvent(9, cacheName, notGen2CountBefore);
			}
		}

		// Token: 0x06003BBB RID: 15291 RVA: 0x000E12D6 File Offset: 0x000DF4D6
		[Event(10, Level = EventLevel.Verbose)]
		public void FreeBuffer(string cacheName, ulong objectId, int objectHash, int freeCountBefore)
		{
			if (base.IsEnabled())
			{
				base.WriteEvent(10, new object[]
				{
					cacheName,
					objectId,
					objectHash,
					freeCountBefore
				});
			}
		}

		// Token: 0x06003BBC RID: 15292 RVA: 0x000E130E File Offset: 0x000DF50E
		[Event(11)]
		public void FreeBufferStillTooYoung(string cacheName, int notGen2CountBefore)
		{
			if (base.IsEnabled())
			{
				base.WriteEvent(11, cacheName, notGen2CountBefore);
			}
		}

		// Token: 0x06003BBD RID: 15293 RVA: 0x000E1322 File Offset: 0x000DF522
		[Event(13)]
		public void TrimCheck(string cacheName, int totalBuffs, bool neededMoreThanFreeList, int deltaMSec)
		{
			if (base.IsEnabled())
			{
				base.WriteEvent(13, new object[]
				{
					cacheName,
					totalBuffs,
					neededMoreThanFreeList,
					deltaMSec
				});
			}
		}

		// Token: 0x06003BBE RID: 15294 RVA: 0x000E135A File Offset: 0x000DF55A
		[Event(14)]
		public void TrimFree(string cacheName, int totalBuffs, int freeListCount, int toBeFreed)
		{
			if (base.IsEnabled())
			{
				base.WriteEvent(14, new object[]
				{
					cacheName,
					totalBuffs,
					freeListCount,
					toBeFreed
				});
			}
		}

		// Token: 0x06003BBF RID: 15295 RVA: 0x000E1392 File Offset: 0x000DF592
		[Event(15)]
		public void TrimExperiment(string cacheName, int totalBuffs, int freeListCount, int numTrimTrial)
		{
			if (base.IsEnabled())
			{
				base.WriteEvent(15, new object[]
				{
					cacheName,
					totalBuffs,
					freeListCount,
					numTrimTrial
				});
			}
		}

		// Token: 0x06003BC0 RID: 15296 RVA: 0x000E13CA File Offset: 0x000DF5CA
		[Event(16)]
		public void TrimFreeSizeOK(string cacheName, int totalBuffs, int freeListCount)
		{
			if (base.IsEnabled())
			{
				base.WriteEvent(16, cacheName, totalBuffs, freeListCount);
			}
		}

		// Token: 0x06003BC1 RID: 15297 RVA: 0x000E13DF File Offset: 0x000DF5DF
		[Event(17)]
		public void TrimFlush(string cacheName, int totalBuffs, int freeListCount, int notGen2CountBefore)
		{
			if (base.IsEnabled())
			{
				base.WriteEvent(17, new object[]
				{
					cacheName,
					totalBuffs,
					freeListCount,
					notGen2CountBefore
				});
			}
		}

		// Token: 0x06003BC2 RID: 15298 RVA: 0x000E1417 File Offset: 0x000DF617
		[Event(20)]
		public void AgePendingBuffersResults(string cacheName, int promotedToFreeListCount, int heldBackCount)
		{
			if (base.IsEnabled())
			{
				base.WriteEvent(20, cacheName, promotedToFreeListCount, heldBackCount);
			}
		}

		// Token: 0x06003BC3 RID: 15299 RVA: 0x000E142C File Offset: 0x000DF62C
		[Event(21)]
		public void WalkFreeListResult(string cacheName, int freeListCount, int gen0BuffersInFreeList)
		{
			if (base.IsEnabled())
			{
				base.WriteEvent(21, cacheName, freeListCount, gen0BuffersInFreeList);
			}
		}

		// Token: 0x06003BC4 RID: 15300 RVA: 0x000E1441 File Offset: 0x000DF641
		[Event(22)]
		public void FreeBufferNull(string cacheName, int freeCountBefore)
		{
			if (base.IsEnabled())
			{
				base.WriteEvent(22, cacheName, freeCountBefore);
			}
		}

		// Token: 0x06003BC5 RID: 15301 RVA: 0x000E1458 File Offset: 0x000DF658
		internal static ulong AddressOf(object obj)
		{
			byte[] array = obj as byte[];
			if (array != null)
			{
				return (ulong)PinnableBufferCacheEventSource.AddressOfByteArray(array);
			}
			return 0UL;
		}

		// Token: 0x06003BC6 RID: 15302 RVA: 0x000E1478 File Offset: 0x000DF678
		[SecuritySafeCritical]
		internal unsafe static long AddressOfByteArray(byte[] array)
		{
			if (array == null)
			{
				return 0L;
			}
			byte* ptr;
			if (array == null || array.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &array[0];
			}
			return ptr - 2 * sizeof(void*);
		}

		// Token: 0x0400191E RID: 6430
		public static readonly PinnableBufferCacheEventSource Log = new PinnableBufferCacheEventSource();
	}
}
