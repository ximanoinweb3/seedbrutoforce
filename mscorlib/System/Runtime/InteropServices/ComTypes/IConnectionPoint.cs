using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x020009F9 RID: 2553
	[Guid("B196B286-BAB4-101A-B69C-00AA00341D07")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[__DynamicallyInvokable]
	[ComImport]
	public interface IConnectionPoint
	{
		// Token: 0x060064ED RID: 25837
		[__DynamicallyInvokable]
		void GetConnectionInterface(out Guid pIID);

		// Token: 0x060064EE RID: 25838
		[__DynamicallyInvokable]
		void GetConnectionPointContainer(out IConnectionPointContainer ppCPC);

		// Token: 0x060064EF RID: 25839
		[__DynamicallyInvokable]
		void Advise([MarshalAs(UnmanagedType.Interface)] object pUnkSink, out int pdwCookie);

		// Token: 0x060064F0 RID: 25840
		[__DynamicallyInvokable]
		void Unadvise(int dwCookie);

		// Token: 0x060064F1 RID: 25841
		[__DynamicallyInvokable]
		void EnumConnections(out IEnumConnections ppEnum);
	}
}
