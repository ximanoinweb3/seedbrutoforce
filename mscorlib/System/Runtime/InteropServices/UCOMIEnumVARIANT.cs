using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000958 RID: 2392
	[Obsolete("Use System.Runtime.InteropServices.ComTypes.IEnumVARIANT instead. http://go.microsoft.com/fwlink/?linkid=14202", false)]
	[Guid("00020404-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface UCOMIEnumVARIANT
	{
		// Token: 0x06006173 RID: 24947
		[PreserveSig]
		int Next(int celt, int rgvar, int pceltFetched);

		// Token: 0x06006174 RID: 24948
		[PreserveSig]
		int Skip(int celt);

		// Token: 0x06006175 RID: 24949
		[PreserveSig]
		int Reset();

		// Token: 0x06006176 RID: 24950
		void Clone(int ppenum);
	}
}
