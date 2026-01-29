using System;
using System.Runtime.InteropServices;

namespace System.Collections
{
	// Token: 0x02000472 RID: 1138
	[Guid("496B0ABF-CDEE-11d3-88E8-00902754C43A")]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public interface IEnumerator
	{
		// Token: 0x06003793 RID: 14227
		[__DynamicallyInvokable]
		bool MoveNext();

		// Token: 0x17000861 RID: 2145
		// (get) Token: 0x06003794 RID: 14228
		[__DynamicallyInvokable]
		object Current { [__DynamicallyInvokable] get; }

		// Token: 0x06003795 RID: 14229
		[__DynamicallyInvokable]
		void Reset();
	}
}
