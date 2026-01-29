using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x02000A00 RID: 2560
	[Guid("00000101-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[__DynamicallyInvokable]
	[ComImport]
	public interface IEnumString
	{
		// Token: 0x06006502 RID: 25858
		[PreserveSig]
		int Next(int celt, [MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.LPWStr, SizeParamIndex = 0)] [Out] string[] rgelt, IntPtr pceltFetched);

		// Token: 0x06006503 RID: 25859
		[__DynamicallyInvokable]
		[PreserveSig]
		int Skip(int celt);

		// Token: 0x06006504 RID: 25860
		[__DynamicallyInvokable]
		void Reset();

		// Token: 0x06006505 RID: 25861
		[__DynamicallyInvokable]
		void Clone(out IEnumString ppenum);
	}
}
