using System;
using System.Runtime.InteropServices;

namespace System.Threading
{
	// Token: 0x020004D1 RID: 1233
	[ComVisible(true)]
	public struct LockCookie
	{
		// Token: 0x06003B2E RID: 15150 RVA: 0x000DF7BA File Offset: 0x000DD9BA
		public override int GetHashCode()
		{
			return this._dwFlags + this._dwWriterSeqNum + this._wReaderAndWriterLevel + this._dwThreadID;
		}

		// Token: 0x06003B2F RID: 15151 RVA: 0x000DF7D7 File Offset: 0x000DD9D7
		public override bool Equals(object obj)
		{
			return obj is LockCookie && this.Equals((LockCookie)obj);
		}

		// Token: 0x06003B30 RID: 15152 RVA: 0x000DF7EF File Offset: 0x000DD9EF
		public bool Equals(LockCookie obj)
		{
			return obj._dwFlags == this._dwFlags && obj._dwWriterSeqNum == this._dwWriterSeqNum && obj._wReaderAndWriterLevel == this._wReaderAndWriterLevel && obj._dwThreadID == this._dwThreadID;
		}

		// Token: 0x06003B31 RID: 15153 RVA: 0x000DF82B File Offset: 0x000DDA2B
		public static bool operator ==(LockCookie a, LockCookie b)
		{
			return a.Equals(b);
		}

		// Token: 0x06003B32 RID: 15154 RVA: 0x000DF835 File Offset: 0x000DDA35
		public static bool operator !=(LockCookie a, LockCookie b)
		{
			return !(a == b);
		}

		// Token: 0x040018E4 RID: 6372
		private int _dwFlags;

		// Token: 0x040018E5 RID: 6373
		private int _dwWriterSeqNum;

		// Token: 0x040018E6 RID: 6374
		private int _wReaderAndWriterLevel;

		// Token: 0x040018E7 RID: 6375
		private int _dwThreadID;
	}
}
