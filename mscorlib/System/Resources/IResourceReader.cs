using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.Resources
{
	// Token: 0x02000361 RID: 865
	[ComVisible(true)]
	public interface IResourceReader : IEnumerable, IDisposable
	{
		// Token: 0x06002BC6 RID: 11206
		void Close();

		// Token: 0x06002BC7 RID: 11207
		IDictionaryEnumerator GetEnumerator();
	}
}
