using System;
using System.Runtime.InteropServices;

namespace System.Collections
{
	// Token: 0x0200046F RID: 1135
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public interface IDictionary : ICollection, IEnumerable
	{
		// Token: 0x17000859 RID: 2137
		[__DynamicallyInvokable]
		object this[object key]
		{
			[__DynamicallyInvokable]
			get;
			[__DynamicallyInvokable]
			set;
		}

		// Token: 0x1700085A RID: 2138
		// (get) Token: 0x06003786 RID: 14214
		[__DynamicallyInvokable]
		ICollection Keys { [__DynamicallyInvokable] get; }

		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x06003787 RID: 14215
		[__DynamicallyInvokable]
		ICollection Values { [__DynamicallyInvokable] get; }

		// Token: 0x06003788 RID: 14216
		[__DynamicallyInvokable]
		bool Contains(object key);

		// Token: 0x06003789 RID: 14217
		[__DynamicallyInvokable]
		void Add(object key, object value);

		// Token: 0x0600378A RID: 14218
		[__DynamicallyInvokable]
		void Clear();

		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x0600378B RID: 14219
		[__DynamicallyInvokable]
		bool IsReadOnly { [__DynamicallyInvokable] get; }

		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x0600378C RID: 14220
		[__DynamicallyInvokable]
		bool IsFixedSize { [__DynamicallyInvokable] get; }

		// Token: 0x0600378D RID: 14221
		[__DynamicallyInvokable]
		IDictionaryEnumerator GetEnumerator();

		// Token: 0x0600378E RID: 14222
		[__DynamicallyInvokable]
		void Remove(object key);
	}
}
