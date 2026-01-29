using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000956 RID: 2390
	[Obsolete("Use System.Runtime.InteropServices.ComTypes.IEnumConnectionPoints instead. http://go.microsoft.com/fwlink/?linkid=14202", false)]
	[Guid("B196B285-BAB4-101A-B69C-00AA00341D07")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface UCOMIEnumConnectionPoints
	{
		// Token: 0x0600616B RID: 24939
		[PreserveSig]
		int Next(int celt, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [Out] UCOMIConnectionPoint[] rgelt, out int pceltFetched);

		// Token: 0x0600616C RID: 24940
		[PreserveSig]
		int Skip(int celt);

		// Token: 0x0600616D RID: 24941
		[PreserveSig]
		int Reset();

		// Token: 0x0600616E RID: 24942
		void Clone(out UCOMIEnumConnectionPoints ppenum);
	}
}
