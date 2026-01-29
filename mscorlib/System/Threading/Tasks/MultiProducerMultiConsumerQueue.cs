using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;

namespace System.Threading.Tasks
{
	// Token: 0x02000556 RID: 1366
	[DebuggerDisplay("Count = {Count}")]
	internal sealed class MultiProducerMultiConsumerQueue<T> : ConcurrentQueue<!0>, IProducerConsumerQueue<!0>, IEnumerable<!0>, IEnumerable
	{
		// Token: 0x0600413E RID: 16702 RVA: 0x000F2817 File Offset: 0x000F0A17
		void IProducerConsumerQueue<!0>.Enqueue(T item)
		{
			base.Enqueue(item);
		}

		// Token: 0x0600413F RID: 16703 RVA: 0x000F2820 File Offset: 0x000F0A20
		bool IProducerConsumerQueue<!0>.TryDequeue(out T result)
		{
			return base.TryDequeue(out result);
		}

		// Token: 0x170009CA RID: 2506
		// (get) Token: 0x06004140 RID: 16704 RVA: 0x000F2829 File Offset: 0x000F0A29
		bool IProducerConsumerQueue<!0>.IsEmpty
		{
			get
			{
				return base.IsEmpty;
			}
		}

		// Token: 0x170009CB RID: 2507
		// (get) Token: 0x06004141 RID: 16705 RVA: 0x000F2831 File Offset: 0x000F0A31
		int IProducerConsumerQueue<!0>.Count
		{
			get
			{
				return base.Count;
			}
		}

		// Token: 0x06004142 RID: 16706 RVA: 0x000F2839 File Offset: 0x000F0A39
		int IProducerConsumerQueue<!0>.GetCountSafe(object syncObj)
		{
			return base.Count;
		}
	}
}
