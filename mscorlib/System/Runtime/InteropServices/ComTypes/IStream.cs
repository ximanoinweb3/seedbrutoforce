using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x02000A09 RID: 2569
	[Guid("0000000c-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[__DynamicallyInvokable]
	[ComImport]
	public interface IStream
	{
		// Token: 0x0600653B RID: 25915
		void Read([MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] [Out] byte[] pv, int cb, IntPtr pcbRead);

		// Token: 0x0600653C RID: 25916
		void Write([MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] byte[] pv, int cb, IntPtr pcbWritten);

		// Token: 0x0600653D RID: 25917
		void Seek(long dlibMove, int dwOrigin, IntPtr plibNewPosition);

		// Token: 0x0600653E RID: 25918
		[__DynamicallyInvokable]
		void SetSize(long libNewSize);

		// Token: 0x0600653F RID: 25919
		void CopyTo(IStream pstm, long cb, IntPtr pcbRead, IntPtr pcbWritten);

		// Token: 0x06006540 RID: 25920
		[__DynamicallyInvokable]
		void Commit(int grfCommitFlags);

		// Token: 0x06006541 RID: 25921
		[__DynamicallyInvokable]
		void Revert();

		// Token: 0x06006542 RID: 25922
		[__DynamicallyInvokable]
		void LockRegion(long libOffset, long cb, int dwLockType);

		// Token: 0x06006543 RID: 25923
		[__DynamicallyInvokable]
		void UnlockRegion(long libOffset, long cb, int dwLockType);

		// Token: 0x06006544 RID: 25924
		[__DynamicallyInvokable]
		void Stat(out STATSTG pstatstg, int grfStatFlag);

		// Token: 0x06006545 RID: 25925
		[__DynamicallyInvokable]
		void Clone(out IStream ppstm);
	}
}
