using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009EC RID: 2540
	[Guid("913337e9-11a1-4345-a3a2-4e7f956e222d")]
	[ComImport]
	internal interface IVector<T> : IIterable<!0>, IEnumerable<!0>, IEnumerable
	{
		// Token: 0x060064A1 RID: 25761
		T GetAt(uint index);

		// Token: 0x17001168 RID: 4456
		// (get) Token: 0x060064A2 RID: 25762
		uint Size { get; }

		// Token: 0x060064A3 RID: 25763
		IReadOnlyList<T> GetView();

		// Token: 0x060064A4 RID: 25764
		bool IndexOf(T value, out uint index);

		// Token: 0x060064A5 RID: 25765
		void SetAt(uint index, T value);

		// Token: 0x060064A6 RID: 25766
		void InsertAt(uint index, T value);

		// Token: 0x060064A7 RID: 25767
		void RemoveAt(uint index);

		// Token: 0x060064A8 RID: 25768
		void Append(T value);

		// Token: 0x060064A9 RID: 25769
		void RemoveAtEnd();

		// Token: 0x060064AA RID: 25770
		void Clear();

		// Token: 0x060064AB RID: 25771
		uint GetMany(uint startIndex, [Out] T[] items);

		// Token: 0x060064AC RID: 25772
		void ReplaceAll(T[] items);
	}
}
