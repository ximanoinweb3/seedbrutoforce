using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009F2 RID: 2546
	[Guid("e480ce40-a338-4ada-adcf-272272e48cb9")]
	[ComImport]
	internal interface IMapView<K, V> : IIterable<IKeyValuePair<!0, !1>>, IEnumerable<IKeyValuePair<!0, !1>>, IEnumerable
	{
		// Token: 0x060064D1 RID: 25809
		V Lookup(K key);

		// Token: 0x1700116E RID: 4462
		// (get) Token: 0x060064D2 RID: 25810
		uint Size { get; }

		// Token: 0x060064D3 RID: 25811
		bool HasKey(K key);

		// Token: 0x060064D4 RID: 25812
		void Split(out IMapView<K, V> first, out IMapView<K, V> second);
	}
}
