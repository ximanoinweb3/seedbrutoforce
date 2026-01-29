using System;
using System.Security;

namespace System.Text
{
	// Token: 0x02000A3A RID: 2618
	public sealed class DecoderReplacementFallbackBuffer : DecoderFallbackBuffer
	{
		// Token: 0x06006690 RID: 26256 RVA: 0x00159A23 File Offset: 0x00157C23
		public DecoderReplacementFallbackBuffer(DecoderReplacementFallback fallback)
		{
			this.strDefault = fallback.DefaultString;
		}

		// Token: 0x06006691 RID: 26257 RVA: 0x00159A45 File Offset: 0x00157C45
		public override bool Fallback(byte[] bytesUnknown, int index)
		{
			if (this.fallbackCount >= 1)
			{
				base.ThrowLastBytesRecursive(bytesUnknown);
			}
			if (this.strDefault.Length == 0)
			{
				return false;
			}
			this.fallbackCount = this.strDefault.Length;
			this.fallbackIndex = -1;
			return true;
		}

		// Token: 0x06006692 RID: 26258 RVA: 0x00159A80 File Offset: 0x00157C80
		public override char GetNextChar()
		{
			this.fallbackCount--;
			this.fallbackIndex++;
			if (this.fallbackCount < 0)
			{
				return '\0';
			}
			if (this.fallbackCount == 2147483647)
			{
				this.fallbackCount = -1;
				return '\0';
			}
			return this.strDefault[this.fallbackIndex];
		}

		// Token: 0x06006693 RID: 26259 RVA: 0x00159ADB File Offset: 0x00157CDB
		public override bool MovePrevious()
		{
			if (this.fallbackCount >= -1 && this.fallbackIndex >= 0)
			{
				this.fallbackIndex--;
				this.fallbackCount++;
				return true;
			}
			return false;
		}

		// Token: 0x17001196 RID: 4502
		// (get) Token: 0x06006694 RID: 26260 RVA: 0x00159B0E File Offset: 0x00157D0E
		public override int Remaining
		{
			get
			{
				if (this.fallbackCount >= 0)
				{
					return this.fallbackCount;
				}
				return 0;
			}
		}

		// Token: 0x06006695 RID: 26261 RVA: 0x00159B21 File Offset: 0x00157D21
		[SecuritySafeCritical]
		public override void Reset()
		{
			this.fallbackCount = -1;
			this.fallbackIndex = -1;
			this.byteStart = null;
		}

		// Token: 0x06006696 RID: 26262 RVA: 0x00159B39 File Offset: 0x00157D39
		[SecurityCritical]
		internal unsafe override int InternalFallback(byte[] bytes, byte* pBytes)
		{
			return this.strDefault.Length;
		}

		// Token: 0x04002D96 RID: 11670
		private string strDefault;

		// Token: 0x04002D97 RID: 11671
		private int fallbackCount = -1;

		// Token: 0x04002D98 RID: 11672
		private int fallbackIndex = -1;
	}
}
