using System;
using System.Runtime.InteropServices;

namespace System.Collections
{
	// Token: 0x02000475 RID: 1141
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public interface IList : ICollection, IEnumerable
	{
		// Token: 0x17000862 RID: 2146
		[__DynamicallyInvokable]
		object this[int index]
		{
			[__DynamicallyInvokable]
			get;
			[__DynamicallyInvokable]
			set;
		}

		// Token: 0x0600379B RID: 14235
		[__DynamicallyInvokable]
		int Add(object value);

		// Token: 0x0600379C RID: 14236
		[__DynamicallyInvokable]
		bool Contains(object value);

		// Token: 0x0600379D RID: 14237
		[__DynamicallyInvokable]
		void Clear();

		// Token: 0x17000863 RID: 2147
		// (get) Token: 0x0600379E RID: 14238
		[__DynamicallyInvokable]
		bool IsReadOnly { [__DynamicallyInvokable] get; }

		// Token: 0x17000864 RID: 2148
		// (get) Token: 0x0600379F RID: 14239
		[__DynamicallyInvokable]
		bool IsFixedSize { [__DynamicallyInvokable] get; }

		// Token: 0x060037A0 RID: 14240
		[__DynamicallyInvokable]
		int IndexOf(object value);

		// Token: 0x060037A1 RID: 14241
		[__DynamicallyInvokable]
		void Insert(int index, object value);

		// Token: 0x060037A2 RID: 14242
		[__DynamicallyInvokable]
		void Remove(object value);

		// Token: 0x060037A3 RID: 14243
		[__DynamicallyInvokable]
		void RemoveAt(int index);
	}
}
