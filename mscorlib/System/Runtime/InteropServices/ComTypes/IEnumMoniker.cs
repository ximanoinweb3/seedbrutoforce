using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x020009FC RID: 2556
	[Guid("00000102-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[__DynamicallyInvokable]
	[ComImport]
	public interface IEnumMoniker
	{
		// Token: 0x060064F6 RID: 25846
		[PreserveSig]
		int Next(int celt, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [Out] IMoniker[] rgelt, IntPtr pceltFetched);

		// Token: 0x060064F7 RID: 25847
		[__DynamicallyInvokable]
		[PreserveSig]
		int Skip(int celt);

		// Token: 0x060064F8 RID: 25848
		[__DynamicallyInvokable]
		void Reset();

		// Token: 0x060064F9 RID: 25849
		[__DynamicallyInvokable]
		void Clone(out IEnumMoniker ppenum);
	}
}
