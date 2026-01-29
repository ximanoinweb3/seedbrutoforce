using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200097B RID: 2427
	[Obsolete("Use System.Runtime.InteropServices.ComTypes.ITypeLib instead. http://go.microsoft.com/fwlink/?linkid=14202", false)]
	[Guid("00020402-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface UCOMITypeLib
	{
		// Token: 0x060061C8 RID: 25032
		[PreserveSig]
		int GetTypeInfoCount();

		// Token: 0x060061C9 RID: 25033
		void GetTypeInfo(int index, out UCOMITypeInfo ppTI);

		// Token: 0x060061CA RID: 25034
		void GetTypeInfoType(int index, out TYPEKIND pTKind);

		// Token: 0x060061CB RID: 25035
		void GetTypeInfoOfGuid(ref Guid guid, out UCOMITypeInfo ppTInfo);

		// Token: 0x060061CC RID: 25036
		void GetLibAttr(out IntPtr ppTLibAttr);

		// Token: 0x060061CD RID: 25037
		void GetTypeComp(out UCOMITypeComp ppTComp);

		// Token: 0x060061CE RID: 25038
		void GetDocumentation(int index, out string strName, out string strDocString, out int dwHelpContext, out string strHelpFile);

		// Token: 0x060061CF RID: 25039
		[return: MarshalAs(UnmanagedType.Bool)]
		bool IsName([MarshalAs(UnmanagedType.LPWStr)] string szNameBuf, int lHashVal);

		// Token: 0x060061D0 RID: 25040
		void FindName([MarshalAs(UnmanagedType.LPWStr)] string szNameBuf, int lHashVal, [MarshalAs(UnmanagedType.LPArray)] [Out] UCOMITypeInfo[] ppTInfo, [MarshalAs(UnmanagedType.LPArray)] [Out] int[] rgMemId, ref short pcFound);

		// Token: 0x060061D1 RID: 25041
		[PreserveSig]
		void ReleaseTLibAttr(IntPtr pTLibAttr);
	}
}
