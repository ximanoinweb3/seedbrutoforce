using System;
using System.Runtime.CompilerServices;

namespace System.Collections.Generic
{
	// Token: 0x020004A3 RID: 1187
	[TypeDependency("System.SZArrayHelper")]
	[__DynamicallyInvokable]
	public interface ICollection<T> : IEnumerable<!0>, IEnumerable
	{
		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x0600399B RID: 14747
		[__DynamicallyInvokable]
		int Count { [__DynamicallyInvokable] get; }

		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x0600399C RID: 14748
		[__DynamicallyInvokable]
		bool IsReadOnly { [__DynamicallyInvokable] get; }

		// Token: 0x0600399D RID: 14749
		[__DynamicallyInvokable]
		void Add(T item);

		// Token: 0x0600399E RID: 14750
		[__DynamicallyInvokable]
		void Clear();

		// Token: 0x0600399F RID: 14751
		[__DynamicallyInvokable]
		bool Contains(T item);

		// Token: 0x060039A0 RID: 14752
		[__DynamicallyInvokable]
		void CopyTo(T[] array, int arrayIndex);

		// Token: 0x060039A1 RID: 14753
		[__DynamicallyInvokable]
		bool Remove(T item);
	}
}
