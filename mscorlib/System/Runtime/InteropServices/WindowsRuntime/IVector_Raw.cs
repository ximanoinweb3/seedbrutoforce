using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009ED RID: 2541
	[Guid("913337e9-11a1-4345-a3a2-4e7f956e222d")]
	[ComImport]
	internal interface IVector_Raw<T> : IIterable<!0>, IEnumerable<!0>, IEnumerable
	{
		// Token: 0x060064AD RID: 25773
		T GetAt(uint index);

		// Token: 0x17001169 RID: 4457
		// (get) Token: 0x060064AE RID: 25774
		uint Size { get; }

		// Token: 0x060064AF RID: 25775
		IVectorView<T> GetView();

		// Token: 0x060064B0 RID: 25776
		bool IndexOf(T value, out uint index);

		// Token: 0x060064B1 RID: 25777
		void SetAt(uint index, T value);

		// Token: 0x060064B2 RID: 25778
		void InsertAt(uint index, T value);

		// Token: 0x060064B3 RID: 25779
		void RemoveAt(uint index);

		// Token: 0x060064B4 RID: 25780
		void Append(T value);

		// Token: 0x060064B5 RID: 25781
		void RemoveAtEnd();

		// Token: 0x060064B6 RID: 25782
		void Clear();

		// Token: 0x060064B7 RID: 25783
		uint GetMany(uint startIndex, [Out] T[] items);

		// Token: 0x060064B8 RID: 25784
		void ReplaceAll(T[] items);
	}
}
