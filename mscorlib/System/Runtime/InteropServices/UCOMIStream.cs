using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000960 RID: 2400
	[Obsolete("Use System.Runtime.InteropServices.ComTypes.IStream instead. http://go.microsoft.com/fwlink/?linkid=14202", false)]
	[Guid("0000000c-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface UCOMIStream
	{
		// Token: 0x060061A8 RID: 25000
		void Read([MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] [Out] byte[] pv, int cb, IntPtr pcbRead);

		// Token: 0x060061A9 RID: 25001
		void Write([MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] byte[] pv, int cb, IntPtr pcbWritten);

		// Token: 0x060061AA RID: 25002
		void Seek(long dlibMove, int dwOrigin, IntPtr plibNewPosition);

		// Token: 0x060061AB RID: 25003
		void SetSize(long libNewSize);

		// Token: 0x060061AC RID: 25004
		void CopyTo(UCOMIStream pstm, long cb, IntPtr pcbRead, IntPtr pcbWritten);

		// Token: 0x060061AD RID: 25005
		void Commit(int grfCommitFlags);

		// Token: 0x060061AE RID: 25006
		void Revert();

		// Token: 0x060061AF RID: 25007
		void LockRegion(long libOffset, long cb, int dwLockType);

		// Token: 0x060061B0 RID: 25008
		void UnlockRegion(long libOffset, long cb, int dwLockType);

		// Token: 0x060061B1 RID: 25009
		void Stat(out STATSTG pstatstg, int grfStatFlag);

		// Token: 0x060061B2 RID: 25010
		void Clone(out UCOMIStream ppstm);
	}
}
