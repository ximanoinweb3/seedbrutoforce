using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x020009FE RID: 2558
	[Guid("B196B287-BAB4-101A-B69C-00AA00341D07")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[__DynamicallyInvokable]
	[ComImport]
	public interface IEnumConnections
	{
		// Token: 0x060064FA RID: 25850
		[PreserveSig]
		int Next(int celt, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [Out] CONNECTDATA[] rgelt, IntPtr pceltFetched);

		// Token: 0x060064FB RID: 25851
		[__DynamicallyInvokable]
		[PreserveSig]
		int Skip(int celt);

		// Token: 0x060064FC RID: 25852
		[__DynamicallyInvokable]
		void Reset();

		// Token: 0x060064FD RID: 25853
		[__DynamicallyInvokable]
		void Clone(out IEnumConnections ppenum);
	}
}
