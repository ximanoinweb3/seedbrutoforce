using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000937 RID: 2359
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public interface ICustomAdapter
	{
		// Token: 0x060060FD RID: 24829
		[__DynamicallyInvokable]
		[return: MarshalAs(UnmanagedType.IUnknown)]
		object GetUnderlyingObject();
	}
}
