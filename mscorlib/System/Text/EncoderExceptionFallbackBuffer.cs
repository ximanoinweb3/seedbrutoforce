using System;

namespace System.Text
{
	// Token: 0x02000A40 RID: 2624
	public sealed class EncoderExceptionFallbackBuffer : EncoderFallbackBuffer
	{
		// Token: 0x060066C7 RID: 26311 RVA: 0x0015A811 File Offset: 0x00158A11
		public override bool Fallback(char charUnknown, int index)
		{
			throw new EncoderFallbackException(Environment.GetResourceString("Argument_InvalidCodePageConversionIndex", new object[]
			{
				(int)charUnknown,
				index
			}), charUnknown, index);
		}

		// Token: 0x060066C8 RID: 26312 RVA: 0x0015A83C File Offset: 0x00158A3C
		public override bool Fallback(char charUnknownHigh, char charUnknownLow, int index)
		{
			if (!char.IsHighSurrogate(charUnknownHigh))
			{
				throw new ArgumentOutOfRangeException("charUnknownHigh", Environment.GetResourceString("ArgumentOutOfRange_Range", new object[]
				{
					55296,
					56319
				}));
			}
			if (!char.IsLowSurrogate(charUnknownLow))
			{
				throw new ArgumentOutOfRangeException("CharUnknownLow", Environment.GetResourceString("ArgumentOutOfRange_Range", new object[]
				{
					56320,
					57343
				}));
			}
			int num = char.ConvertToUtf32(charUnknownHigh, charUnknownLow);
			throw new EncoderFallbackException(Environment.GetResourceString("Argument_InvalidCodePageConversionIndex", new object[]
			{
				num,
				index
			}), charUnknownHigh, charUnknownLow, index);
		}

		// Token: 0x060066C9 RID: 26313 RVA: 0x0015A8F5 File Offset: 0x00158AF5
		public override char GetNextChar()
		{
			return '\0';
		}

		// Token: 0x060066CA RID: 26314 RVA: 0x0015A8F8 File Offset: 0x00158AF8
		public override bool MovePrevious()
		{
			return false;
		}

		// Token: 0x170011A1 RID: 4513
		// (get) Token: 0x060066CB RID: 26315 RVA: 0x0015A8FB File Offset: 0x00158AFB
		public override int Remaining
		{
			get
			{
				return 0;
			}
		}
	}
}
