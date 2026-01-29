using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009F1 RID: 2545
	[Guid("3c2925fe-8519-45c1-aa79-197b6718c1c1")]
	[ComImport]
	internal interface IMap<K, V> : IIterable<IKeyValuePair<!0, !1>>, IEnumerable<IKeyValuePair<!0, !1>>, IEnumerable
	{
		// Token: 0x060064CA RID: 25802
		V Lookup(K key);

		// Token: 0x1700116D RID: 4461
		// (get) Token: 0x060064CB RID: 25803
		uint Size { get; }

		// Token: 0x060064CC RID: 25804
		bool HasKey(K key);

		// Token: 0x060064CD RID: 25805
		IReadOnlyDictionary<K, V> GetView();

		// Token: 0x060064CE RID: 25806
		bool Insert(K key, V value);

		// Token: 0x060064CF RID: 25807
		void Remove(K key);

		// Token: 0x060064D0 RID: 25808
		void Clear();
	}
}
