using System;
using System.Globalization;

namespace System.Text
{
	// Token: 0x02000A35 RID: 2613
	public sealed class DecoderExceptionFallbackBuffer : DecoderFallbackBuffer
	{
		// Token: 0x0600666A RID: 26218 RVA: 0x00159521 File Offset: 0x00157721
		public override bool Fallback(byte[] bytesUnknown, int index)
		{
			this.Throw(bytesUnknown, index);
			return true;
		}

		// Token: 0x0600666B RID: 26219 RVA: 0x0015952C File Offset: 0x0015772C
		public override char GetNextChar()
		{
			return '\0';
		}

		// Token: 0x0600666C RID: 26220 RVA: 0x0015952F File Offset: 0x0015772F
		public override bool MovePrevious()
		{
			return false;
		}

		// Token: 0x1700118B RID: 4491
		// (get) Token: 0x0600666D RID: 26221 RVA: 0x00159532 File Offset: 0x00157732
		public override int Remaining
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0600666E RID: 26222 RVA: 0x00159538 File Offset: 0x00157738
		private void Throw(byte[] bytesUnknown, int index)
		{
			StringBuilder stringBuilder = new StringBuilder(bytesUnknown.Length * 3);
			int num = 0;
			while (num < bytesUnknown.Length && num < 20)
			{
				stringBuilder.Append("[");
				stringBuilder.Append(bytesUnknown[num].ToString("X2", CultureInfo.InvariantCulture));
				stringBuilder.Append("]");
				num++;
			}
			if (num == 20)
			{
				stringBuilder.Append(" ...");
			}
			throw new DecoderFallbackException(Environment.GetResourceString("Argument_InvalidCodePageBytesIndex", new object[]
			{
				stringBuilder,
				index
			}), bytesUnknown, index);
		}
	}
}
