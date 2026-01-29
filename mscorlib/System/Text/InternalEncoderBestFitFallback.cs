using System;

namespace System.Text
{
	// Token: 0x02000A3D RID: 2621
	[Serializable]
	internal class InternalEncoderBestFitFallback : EncoderFallback
	{
		// Token: 0x060066B3 RID: 26291 RVA: 0x0015A4C1 File Offset: 0x001586C1
		internal InternalEncoderBestFitFallback(Encoding encoding)
		{
			this.encoding = encoding;
			this.bIsMicrosoftBestFitFallback = true;
		}

		// Token: 0x060066B4 RID: 26292 RVA: 0x0015A4D7 File Offset: 0x001586D7
		public override EncoderFallbackBuffer CreateFallbackBuffer()
		{
			return new InternalEncoderBestFitFallbackBuffer(this);
		}

		// Token: 0x1700119D RID: 4509
		// (get) Token: 0x060066B5 RID: 26293 RVA: 0x0015A4DF File Offset: 0x001586DF
		public override int MaxCharCount
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x060066B6 RID: 26294 RVA: 0x0015A4E4 File Offset: 0x001586E4
		public override bool Equals(object value)
		{
			InternalEncoderBestFitFallback internalEncoderBestFitFallback = value as InternalEncoderBestFitFallback;
			return internalEncoderBestFitFallback != null && this.encoding.CodePage == internalEncoderBestFitFallback.encoding.CodePage;
		}

		// Token: 0x060066B7 RID: 26295 RVA: 0x0015A515 File Offset: 0x00158715
		public override int GetHashCode()
		{
			return this.encoding.CodePage;
		}

		// Token: 0x04002DA0 RID: 11680
		internal Encoding encoding;

		// Token: 0x04002DA1 RID: 11681
		internal char[] arrayBestFit;
	}
}
