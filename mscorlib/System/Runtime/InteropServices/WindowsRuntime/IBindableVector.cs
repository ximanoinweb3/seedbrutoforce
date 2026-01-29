using System;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009EF RID: 2543
	[Guid("393de7de-6fd0-4c0d-bb71-47244a113e93")]
	[ComImport]
	internal interface IBindableVector : IBindableIterable
	{
		// Token: 0x060064BD RID: 25789
		object GetAt(uint index);

		// Token: 0x1700116B RID: 4459
		// (get) Token: 0x060064BE RID: 25790
		uint Size { get; }

		// Token: 0x060064BF RID: 25791
		IBindableVectorView GetView();

		// Token: 0x060064C0 RID: 25792
		bool IndexOf(object value, out uint index);

		// Token: 0x060064C1 RID: 25793
		void SetAt(uint index, object value);

		// Token: 0x060064C2 RID: 25794
		void InsertAt(uint index, object value);

		// Token: 0x060064C3 RID: 25795
		void RemoveAt(uint index);

		// Token: 0x060064C4 RID: 25796
		void Append(object value);

		// Token: 0x060064C5 RID: 25797
		void RemoveAtEnd();

		// Token: 0x060064C6 RID: 25798
		void Clear();
	}
}
