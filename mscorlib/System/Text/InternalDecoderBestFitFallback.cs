using System;

namespace System.Text
{
	// Token: 0x02000A32 RID: 2610
	[Serializable]
	internal sealed class InternalDecoderBestFitFallback : DecoderFallback
	{
		// Token: 0x06006657 RID: 26199 RVA: 0x00159221 File Offset: 0x00157421
		internal InternalDecoderBestFitFallback(Encoding encoding)
		{
			this.encoding = encoding;
			this.bIsMicrosoftBestFitFallback = true;
		}

		// Token: 0x06006658 RID: 26200 RVA: 0x0015923F File Offset: 0x0015743F
		public override DecoderFallbackBuffer CreateFallbackBuffer()
		{
			return new InternalDecoderBestFitFallbackBuffer(this);
		}

		// Token: 0x17001187 RID: 4487
		// (get) Token: 0x06006659 RID: 26201 RVA: 0x00159247 File Offset: 0x00157447
		public override int MaxCharCount
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x0600665A RID: 26202 RVA: 0x0015924C File Offset: 0x0015744C
		public override bool Equals(object value)
		{
			InternalDecoderBestFitFallback internalDecoderBestFitFallback = value as InternalDecoderBestFitFallback;
			return internalDecoderBestFitFallback != null && this.encoding.CodePage == internalDecoderBestFitFallback.encoding.CodePage;
		}

		// Token: 0x0600665B RID: 26203 RVA: 0x0015927D File Offset: 0x0015747D
		public override int GetHashCode()
		{
			return this.encoding.CodePage;
		}

		// Token: 0x04002D85 RID: 11653
		internal Encoding encoding;

		// Token: 0x04002D86 RID: 11654
		internal char[] arrayBestFit;

		// Token: 0x04002D87 RID: 11655
		internal char cReplacement = '?';
	}
}
