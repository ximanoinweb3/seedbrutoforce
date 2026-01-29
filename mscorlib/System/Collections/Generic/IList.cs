using System;
using System.Runtime.CompilerServices;

namespace System.Collections.Generic
{
	// Token: 0x020004A9 RID: 1193
	[TypeDependency("System.SZArrayHelper")]
	[__DynamicallyInvokable]
	public interface IList<T> : ICollection<!0>, IEnumerable<!0>, IEnumerable
	{
		// Token: 0x170008D5 RID: 2261
		[__DynamicallyInvokable]
		T this[int index]
		{
			[__DynamicallyInvokable]
			get;
			[__DynamicallyInvokable]
			set;
		}

		// Token: 0x060039B1 RID: 14769
		[__DynamicallyInvokable]
		int IndexOf(T item);

		// Token: 0x060039B2 RID: 14770
		[__DynamicallyInvokable]
		void Insert(int index, T item);

		// Token: 0x060039B3 RID: 14771
		[__DynamicallyInvokable]
		void RemoveAt(int index);
	}
}
