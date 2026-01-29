using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000950 RID: 2384
	[Obsolete("Use System.Runtime.InteropServices.ComTypes.IConnectionPoint instead. http://go.microsoft.com/fwlink/?linkid=14202", false)]
	[Guid("B196B286-BAB4-101A-B69C-00AA00341D07")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface UCOMIConnectionPoint
	{
		// Token: 0x0600615A RID: 24922
		void GetConnectionInterface(out Guid pIID);

		// Token: 0x0600615B RID: 24923
		void GetConnectionPointContainer(out UCOMIConnectionPointContainer ppCPC);

		// Token: 0x0600615C RID: 24924
		void Advise([MarshalAs(UnmanagedType.Interface)] object pUnkSink, out int pdwCookie);

		// Token: 0x0600615D RID: 24925
		void Unadvise(int dwCookie);

		// Token: 0x0600615E RID: 24926
		void EnumConnections(out UCOMIEnumConnections ppEnum);
	}
}
