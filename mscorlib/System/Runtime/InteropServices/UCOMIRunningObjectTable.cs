using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200095E RID: 2398
	[Obsolete("Use System.Runtime.InteropServices.ComTypes.IRunningObjectTable instead. http://go.microsoft.com/fwlink/?linkid=14202", false)]
	[Guid("00000010-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface UCOMIRunningObjectTable
	{
		// Token: 0x060061A1 RID: 24993
		void Register(int grfFlags, [MarshalAs(UnmanagedType.Interface)] object punkObject, UCOMIMoniker pmkObjectName, out int pdwRegister);

		// Token: 0x060061A2 RID: 24994
		void Revoke(int dwRegister);

		// Token: 0x060061A3 RID: 24995
		void IsRunning(UCOMIMoniker pmkObjectName);

		// Token: 0x060061A4 RID: 24996
		void GetObject(UCOMIMoniker pmkObjectName, [MarshalAs(UnmanagedType.Interface)] out object ppunkObject);

		// Token: 0x060061A5 RID: 24997
		void NoteChangeTime(int dwRegister, ref FILETIME pfiletime);

		// Token: 0x060061A6 RID: 24998
		void GetTimeOfLastChange(UCOMIMoniker pmkObjectName, out FILETIME pfiletime);

		// Token: 0x060061A7 RID: 24999
		void EnumRunning(out UCOMIEnumMoniker ppenumMoniker);
	}
}
