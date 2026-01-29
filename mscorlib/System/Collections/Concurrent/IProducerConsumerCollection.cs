using System;
using System.Collections.Generic;

namespace System.Collections.Concurrent
{
	// Token: 0x0200047E RID: 1150
	[__DynamicallyInvokable]
	public interface IProducerConsumerCollection<T> : IEnumerable<!0>, IEnumerable, ICollection
	{
		// Token: 0x060037FA RID: 14330
		[__DynamicallyInvokable]
		void CopyTo(T[] array, int index);

		// Token: 0x060037FB RID: 14331
		[__DynamicallyInvokable]
		bool TryAdd(T item);

		// Token: 0x060037FC RID: 14332
		[__DynamicallyInvokable]
		bool TryTake(out T item);

		// Token: 0x060037FD RID: 14333
		[__DynamicallyInvokable]
		T[] ToArray();
	}
}
