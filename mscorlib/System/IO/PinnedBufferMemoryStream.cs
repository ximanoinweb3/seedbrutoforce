using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.IO
{
	// Token: 0x0200019E RID: 414
	internal sealed class PinnedBufferMemoryStream : UnmanagedMemoryStream
	{
		// Token: 0x06001961 RID: 6497 RVA: 0x000548A4 File Offset: 0x00052AA4
		[SecurityCritical]
		private PinnedBufferMemoryStream()
		{
		}

		// Token: 0x06001962 RID: 6498 RVA: 0x000548AC File Offset: 0x00052AAC
		[SecurityCritical]
		internal unsafe PinnedBufferMemoryStream(byte[] array)
		{
			int num = array.Length;
			if (num == 0)
			{
				array = new byte[1];
				num = 0;
			}
			this._array = array;
			this._pinningHandle = new GCHandle(array, GCHandleType.Pinned);
			byte[] array2;
			byte* pointer;
			if ((array2 = this._array) == null || array2.Length == 0)
			{
				pointer = null;
			}
			else
			{
				pointer = &array2[0];
			}
			base.Initialize(pointer, (long)num, (long)num, FileAccess.Read, true);
			array2 = null;
		}

		// Token: 0x06001963 RID: 6499 RVA: 0x00054910 File Offset: 0x00052B10
		~PinnedBufferMemoryStream()
		{
			this.Dispose(false);
		}

		// Token: 0x06001964 RID: 6500 RVA: 0x00054940 File Offset: 0x00052B40
		[SecuritySafeCritical]
		protected override void Dispose(bool disposing)
		{
			if (this._isOpen)
			{
				this._pinningHandle.Free();
				this._isOpen = false;
			}
			base.Dispose(disposing);
		}

		// Token: 0x040008EA RID: 2282
		private byte[] _array;

		// Token: 0x040008EB RID: 2283
		private GCHandle _pinningHandle;
	}
}
