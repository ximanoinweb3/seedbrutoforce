using System;

namespace System.Collections.Generic
{
	// Token: 0x020004A5 RID: 1189
	[__DynamicallyInvokable]
	public interface IDictionary<TKey, TValue> : ICollection<KeyValuePair<!0, !1>>, IEnumerable<KeyValuePair<!0, !1>>, IEnumerable
	{
		// Token: 0x170008D1 RID: 2257
		[__DynamicallyInvokable]
		TValue this[TKey key]
		{
			[__DynamicallyInvokable]
			get;
			[__DynamicallyInvokable]
			set;
		}

		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x060039A5 RID: 14757
		[__DynamicallyInvokable]
		ICollection<TKey> Keys { [__DynamicallyInvokable] get; }

		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x060039A6 RID: 14758
		[__DynamicallyInvokable]
		ICollection<TValue> Values { [__DynamicallyInvokable] get; }

		// Token: 0x060039A7 RID: 14759
		[__DynamicallyInvokable]
		bool ContainsKey(TKey key);

		// Token: 0x060039A8 RID: 14760
		[__DynamicallyInvokable]
		void Add(TKey key, TValue value);

		// Token: 0x060039A9 RID: 14761
		[__DynamicallyInvokable]
		bool Remove(TKey key);

		// Token: 0x060039AA RID: 14762
		[__DynamicallyInvokable]
		bool TryGetValue(TKey key, out TValue value);
	}
}
