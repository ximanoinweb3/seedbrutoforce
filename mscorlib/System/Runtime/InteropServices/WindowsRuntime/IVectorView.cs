using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009EE RID: 2542
	[Guid("bbe1fa4c-b0e3-4583-baef-1f1b2e483e56")]
	[ComImport]
	internal interface IVectorView<T> : IIterable<!0>, IEnumerable<!0>, IEnumerable
	{
		// Token: 0x060064B9 RID: 25785
		T GetAt(uint index);

		// Token: 0x1700116A RID: 4458
		// (get) Token: 0x060064BA RID: 25786
		uint Size { get; }

		// Token: 0x060064BB RID: 25787
		bool IndexOf(T value, out uint index);

		// Token: 0x060064BC RID: 25788
		uint GetMany(uint startIndex, [Out] T[] items);
	}
}
