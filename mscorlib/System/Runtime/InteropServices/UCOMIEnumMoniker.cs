using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000953 RID: 2387
	[Obsolete("Use System.Runtime.InteropServices.ComTypes.IEnumMoniker instead. http://go.microsoft.com/fwlink/?linkid=14202", false)]
	[Guid("00000102-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface UCOMIEnumMoniker
	{
		// Token: 0x06006163 RID: 24931
		[PreserveSig]
		int Next(int celt, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [Out] UCOMIMoniker[] rgelt, out int pceltFetched);

		// Token: 0x06006164 RID: 24932
		[PreserveSig]
		int Skip(int celt);

		// Token: 0x06006165 RID: 24933
		[PreserveSig]
		int Reset();

		// Token: 0x06006166 RID: 24934
		void Clone(out UCOMIEnumMoniker ppenum);
	}
}
