using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x02000A01 RID: 2561
	[Guid("00020404-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[__DynamicallyInvokable]
	[ComImport]
	public interface IEnumVARIANT
	{
		// Token: 0x06006506 RID: 25862
		[PreserveSig]
		int Next(int celt, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [Out] object[] rgVar, IntPtr pceltFetched);

		// Token: 0x06006507 RID: 25863
		[__DynamicallyInvokable]
		[PreserveSig]
		int Skip(int celt);

		// Token: 0x06006508 RID: 25864
		[__DynamicallyInvokable]
		[PreserveSig]
		int Reset();

		// Token: 0x06006509 RID: 25865
		[__DynamicallyInvokable]
		IEnumVARIANT Clone();
	}
}
