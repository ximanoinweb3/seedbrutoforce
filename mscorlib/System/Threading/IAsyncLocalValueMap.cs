using System;

namespace System.Threading
{
	// Token: 0x020004BB RID: 1211
	internal interface IAsyncLocalValueMap
	{
		// Token: 0x06003A5C RID: 14940
		bool TryGetValue(IAsyncLocal key, out object value);

		// Token: 0x06003A5D RID: 14941
		IAsyncLocalValueMap Set(IAsyncLocal key, object value, bool treatNullValueAsNonexistent);
	}
}
