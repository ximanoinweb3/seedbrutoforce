using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Serialization
{
	// Token: 0x02000704 RID: 1796
	[ComVisible(true)]
	public interface IDeserializationCallback
	{
		// Token: 0x0600507D RID: 20605
		void OnDeserialization(object sender);
	}
}
