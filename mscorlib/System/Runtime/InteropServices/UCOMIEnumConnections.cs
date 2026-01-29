using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000955 RID: 2389
	[Obsolete("Use System.Runtime.InteropServices.ComTypes.IEnumConnections instead. http://go.microsoft.com/fwlink/?linkid=14202", false)]
	[Guid("B196B287-BAB4-101A-B69C-00AA00341D07")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface UCOMIEnumConnections
	{
		// Token: 0x06006167 RID: 24935
		[PreserveSig]
		int Next(int celt, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [Out] CONNECTDATA[] rgelt, out int pceltFetched);

		// Token: 0x06006168 RID: 24936
		[PreserveSig]
		int Skip(int celt);

		// Token: 0x06006169 RID: 24937
		[PreserveSig]
		void Reset();

		// Token: 0x0600616A RID: 24938
		void Clone(out UCOMIEnumConnections ppenum);
	}
}
