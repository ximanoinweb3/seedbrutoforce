using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Threading.Tasks
{
	// Token: 0x02000555 RID: 1365
	internal interface IProducerConsumerQueue<T> : IEnumerable<!0>, IEnumerable
	{
		// Token: 0x06004139 RID: 16697
		void Enqueue(T item);

		// Token: 0x0600413A RID: 16698
		bool TryDequeue(out T result);

		// Token: 0x170009C8 RID: 2504
		// (get) Token: 0x0600413B RID: 16699
		bool IsEmpty { get; }

		// Token: 0x170009C9 RID: 2505
		// (get) Token: 0x0600413C RID: 16700
		int Count { get; }

		// Token: 0x0600413D RID: 16701
		int GetCountSafe(object syncObj);
	}
}
