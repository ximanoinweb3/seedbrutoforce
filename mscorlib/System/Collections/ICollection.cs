using System;
using System.Runtime.InteropServices;

namespace System.Collections
{
	// Token: 0x0200046D RID: 1133
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public interface ICollection : IEnumerable
	{
		// Token: 0x0600377F RID: 14207
		[__DynamicallyInvokable]
		void CopyTo(Array array, int index);

		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x06003780 RID: 14208
		[__DynamicallyInvokable]
		int Count { [__DynamicallyInvokable] get; }

		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x06003781 RID: 14209
		[__DynamicallyInvokable]
		object SyncRoot { [__DynamicallyInvokable] get; }

		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x06003782 RID: 14210
		[__DynamicallyInvokable]
		bool IsSynchronized { [__DynamicallyInvokable] get; }
	}
}
