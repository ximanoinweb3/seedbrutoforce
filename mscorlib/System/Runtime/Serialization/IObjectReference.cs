using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Serialization
{
	// Token: 0x02000707 RID: 1799
	[ComVisible(true)]
	public interface IObjectReference
	{
		// Token: 0x06005097 RID: 20631
		[SecurityCritical]
		object GetRealObject(StreamingContext context);
	}
}
