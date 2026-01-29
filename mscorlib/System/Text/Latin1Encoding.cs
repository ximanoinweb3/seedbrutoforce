using System;
using System.Runtime.Serialization;
using System.Security;

namespace System.Text
{
	// Token: 0x02000A4B RID: 2635
	[Serializable]
	internal class Latin1Encoding : EncodingNLS, ISerializable
	{
		// Token: 0x0600677D RID: 26493 RVA: 0x0015D17E File Offset: 0x0015B37E
		public Latin1Encoding() : base(28591)
		{
		}

		// Token: 0x0600677E RID: 26494 RVA: 0x0015D18B File Offset: 0x0015B38B
		internal Latin1Encoding(SerializationInfo info, StreamingContext context) : base(28591)
		{
			base.DeserializeEncoding(info, context);
		}

		// Token: 0x0600677F RID: 26495 RVA: 0x0015D1A0 File Offset: 0x0015B3A0
		[SecurityCritical]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.SerializeEncoding(info, context);
			info.AddValue("CodePageEncoding+maxCharSize", 1);
			info.AddValue("CodePageEncoding+m_codePage", this.CodePage);
			info.AddValue("CodePageEncoding+dataItem", null);
		}

		// Token: 0x06006780 RID: 26496 RVA: 0x0015D1D4 File Offset: 0x0015B3D4
		[SecurityCritical]
		internal unsafe override int GetByteCount(char* chars, int charCount, EncoderNLS encoder)
		{
			char c = '\0';
			EncoderReplacementFallback encoderReplacementFallback;
			if (encoder != null)
			{
				c = encoder.charLeftOver;
				encoderReplacementFallback = (encoder.Fallback as EncoderReplacementFallback);
			}
			else
			{
				encoderReplacementFallback = (base.EncoderFallback as EncoderReplacementFallback);
			}
			if (encoderReplacementFallback != null && encoderReplacementFallback.MaxCharCount == 1)
			{
				if (c > '\0')
				{
					charCount++;
				}
				return charCount;
			}
			int num = 0;
			char* ptr = chars + charCount;
			EncoderFallbackBuffer encoderFallbackBuffer = null;
			if (c > '\0')
			{
				encoderFallbackBuffer = encoder.FallbackBuffer;
				encoderFallbackBuffer.InternalInitialize(chars, ptr, encoder, false);
				encoderFallbackBuffer.InternalFallback(c, ref chars);
			}
			char c2;
			while ((c2 = ((encoderFallbackBuffer == null) ? '\0' : encoderFallbackBuffer.InternalGetNextChar())) != '\0' || chars < ptr)
			{
				if (c2 == '\0')
				{
					c2 = *chars;
					chars++;
				}
				if (c2 > 'ÿ')
				{
					if (encoderFallbackBuffer == null)
					{
						if (encoder == null)
						{
							encoderFallbackBuffer = this.encoderFallback.CreateFallbackBuffer();
						}
						else
						{
							encoderFallbackBuffer = encoder.FallbackBuffer;
						}
						encoderFallbackBuffer.InternalInitialize(ptr - charCount, ptr, encoder, false);
					}
					encoderFallbackBuffer.InternalFallback(c2, ref chars);
				}
				else
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06006781 RID: 26497 RVA: 0x0015D2BC File Offset: 0x0015B4BC
		[SecurityCritical]
		internal unsafe override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, EncoderNLS encoder)
		{
			char c = '\0';
			EncoderReplacementFallback encoderReplacementFallback;
			if (encoder != null)
			{
				c = encoder.charLeftOver;
				encoderReplacementFallback = (encoder.Fallback as EncoderReplacementFallback);
			}
			else
			{
				encoderReplacementFallback = (base.EncoderFallback as EncoderReplacementFallback);
			}
			char* ptr = chars + charCount;
			byte* ptr2 = bytes;
			char* ptr3 = chars;
			if (encoderReplacementFallback != null && encoderReplacementFallback.MaxCharCount == 1)
			{
				char c2 = encoderReplacementFallback.DefaultString[0];
				if (c2 <= 'ÿ')
				{
					if (c > '\0')
					{
						if (byteCount == 0)
						{
							base.ThrowBytesOverflow(encoder, true);
						}
						*(bytes++) = (byte)c2;
						byteCount--;
					}
					if (byteCount < charCount)
					{
						base.ThrowBytesOverflow(encoder, byteCount < 1);
						ptr = chars + byteCount;
					}
					while (chars < ptr)
					{
						char c3 = *(chars++);
						if (c3 > 'ÿ')
						{
							*(bytes++) = (byte)c2;
						}
						else
						{
							*(bytes++) = (byte)c3;
						}
					}
					if (encoder != null)
					{
						encoder.charLeftOver = '\0';
						encoder.m_charsUsed = (int)((long)(chars - ptr3));
					}
					return (int)((long)(bytes - ptr2));
				}
			}
			byte* ptr4 = bytes + byteCount;
			EncoderFallbackBuffer encoderFallbackBuffer = null;
			if (c > '\0')
			{
				encoderFallbackBuffer = encoder.FallbackBuffer;
				encoderFallbackBuffer.InternalInitialize(chars, ptr, encoder, true);
				encoderFallbackBuffer.InternalFallback(c, ref chars);
				if ((long)encoderFallbackBuffer.Remaining > (long)(ptr4 - bytes))
				{
					base.ThrowBytesOverflow(encoder, true);
				}
			}
			char c4;
			while ((c4 = ((encoderFallbackBuffer == null) ? '\0' : encoderFallbackBuffer.InternalGetNextChar())) != '\0' || chars < ptr)
			{
				if (c4 == '\0')
				{
					c4 = *chars;
					chars++;
				}
				if (c4 > 'ÿ')
				{
					if (encoderFallbackBuffer == null)
					{
						if (encoder == null)
						{
							encoderFallbackBuffer = this.encoderFallback.CreateFallbackBuffer();
						}
						else
						{
							encoderFallbackBuffer = encoder.FallbackBuffer;
						}
						encoderFallbackBuffer.InternalInitialize(ptr - charCount, ptr, encoder, true);
					}
					encoderFallbackBuffer.InternalFallback(c4, ref chars);
					if ((long)encoderFallbackBuffer.Remaining > (long)(ptr4 - bytes))
					{
						chars--;
						encoderFallbackBuffer.InternalReset();
						base.ThrowBytesOverflow(encoder, chars == ptr3);
						break;
					}
				}
				else
				{
					if (bytes >= ptr4)
					{
						if (encoderFallbackBuffer == null || !encoderFallbackBuffer.bFallingBack)
						{
							chars--;
						}
						base.ThrowBytesOverflow(encoder, chars == ptr3);
						break;
					}
					*bytes = (byte)c4;
					bytes++;
				}
			}
			if (encoder != null)
			{
				if (encoderFallbackBuffer != null && !encoderFallbackBuffer.bUsedEncoder)
				{
					encoder.charLeftOver = '\0';
				}
				encoder.m_charsUsed = (int)((long)(chars - ptr3));
			}
			return (int)((long)(bytes - ptr2));
		}

		// Token: 0x06006782 RID: 26498 RVA: 0x0015D505 File Offset: 0x0015B705
		[SecurityCritical]
		internal unsafe override int GetCharCount(byte* bytes, int count, DecoderNLS decoder)
		{
			return count;
		}

		// Token: 0x06006783 RID: 26499 RVA: 0x0015D508 File Offset: 0x0015B708
		[SecurityCritical]
		internal unsafe override int GetChars(byte* bytes, int byteCount, char* chars, int charCount, DecoderNLS decoder)
		{
			if (charCount < byteCount)
			{
				base.ThrowCharsOverflow(decoder, charCount < 1);
				byteCount = charCount;
			}
			byte* ptr = bytes + byteCount;
			while (bytes < ptr)
			{
				*chars = (char)(*bytes);
				chars++;
				bytes++;
			}
			if (decoder != null)
			{
				decoder.m_bytesUsed = byteCount;
			}
			return byteCount;
		}

		// Token: 0x06006784 RID: 26500 RVA: 0x0015D550 File Offset: 0x0015B750
		public override int GetMaxByteCount(int charCount)
		{
			if (charCount < 0)
			{
				throw new ArgumentOutOfRangeException("charCount", Environment.GetResourceString("ArgumentOutOfRange_NeedNonNegNum"));
			}
			long num = (long)charCount + 1L;
			if (base.EncoderFallback.MaxCharCount > 1)
			{
				num *= (long)base.EncoderFallback.MaxCharCount;
			}
			if (num > 2147483647L)
			{
				throw new ArgumentOutOfRangeException("charCount", Environment.GetResourceString("ArgumentOutOfRange_GetByteCountOverflow"));
			}
			return (int)num;
		}

		// Token: 0x06006785 RID: 26501 RVA: 0x0015D5BC File Offset: 0x0015B7BC
		public override int GetMaxCharCount(int byteCount)
		{
			if (byteCount < 0)
			{
				throw new ArgumentOutOfRangeException("byteCount", Environment.GetResourceString("ArgumentOutOfRange_NeedNonNegNum"));
			}
			long num = (long)byteCount;
			if (base.DecoderFallback.MaxCharCount > 1)
			{
				num *= (long)base.DecoderFallback.MaxCharCount;
			}
			if (num > 2147483647L)
			{
				throw new ArgumentOutOfRangeException("byteCount", Environment.GetResourceString("ArgumentOutOfRange_GetCharCountOverflow"));
			}
			return (int)num;
		}

		// Token: 0x170011C8 RID: 4552
		// (get) Token: 0x06006786 RID: 26502 RVA: 0x0015D622 File Offset: 0x0015B822
		public override bool IsSingleByte
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06006787 RID: 26503 RVA: 0x0015D625 File Offset: 0x0015B825
		public override bool IsAlwaysNormalized(NormalizationForm form)
		{
			return form == NormalizationForm.FormC;
		}

		// Token: 0x06006788 RID: 26504 RVA: 0x0015D62B File Offset: 0x0015B82B
		internal override char[] GetBestFitUnicodeToBytesData()
		{
			return Latin1Encoding.arrayCharBestFit;
		}

		// Token: 0x04002E1A RID: 11802
		private static readonly char[] arrayCharBestFit = new char[]
		{
			'Ā',
			'A',
			'ā',
			'a',
			'Ă',
			'A',
			'ă',
			'a',
			'Ą',
			'A',
			'ą',
			'a',
			'Ć',
			'C',
			'ć',
			'c',
			'Ĉ',
			'C',
			'ĉ',
			'c',
			'Ċ',
			'C',
			'ċ',
			'c',
			'Č',
			'C',
			'č',
			'c',
			'Ď',
			'D',
			'ď',
			'd',
			'Đ',
			'D',
			'đ',
			'd',
			'Ē',
			'E',
			'ē',
			'e',
			'Ĕ',
			'E',
			'ĕ',
			'e',
			'Ė',
			'E',
			'ė',
			'e',
			'Ę',
			'E',
			'ę',
			'e',
			'Ě',
			'E',
			'ě',
			'e',
			'Ĝ',
			'G',
			'ĝ',
			'g',
			'Ğ',
			'G',
			'ğ',
			'g',
			'Ġ',
			'G',
			'ġ',
			'g',
			'Ģ',
			'G',
			'ģ',
			'g',
			'Ĥ',
			'H',
			'ĥ',
			'h',
			'Ħ',
			'H',
			'ħ',
			'h',
			'Ĩ',
			'I',
			'ĩ',
			'i',
			'Ī',
			'I',
			'ī',
			'i',
			'Ĭ',
			'I',
			'ĭ',
			'i',
			'Į',
			'I',
			'į',
			'i',
			'İ',
			'I',
			'ı',
			'i',
			'Ĵ',
			'J',
			'ĵ',
			'j',
			'Ķ',
			'K',
			'ķ',
			'k',
			'Ĺ',
			'L',
			'ĺ',
			'l',
			'Ļ',
			'L',
			'ļ',
			'l',
			'Ľ',
			'L',
			'ľ',
			'l',
			'Ł',
			'L',
			'ł',
			'l',
			'Ń',
			'N',
			'ń',
			'n',
			'Ņ',
			'N',
			'ņ',
			'n',
			'Ň',
			'N',
			'ň',
			'n',
			'Ō',
			'O',
			'ō',
			'o',
			'Ŏ',
			'O',
			'ŏ',
			'o',
			'Ő',
			'O',
			'ő',
			'o',
			'Œ',
			'O',
			'œ',
			'o',
			'Ŕ',
			'R',
			'ŕ',
			'r',
			'Ŗ',
			'R',
			'ŗ',
			'r',
			'Ř',
			'R',
			'ř',
			'r',
			'Ś',
			'S',
			'ś',
			's',
			'Ŝ',
			'S',
			'ŝ',
			's',
			'Ş',
			'S',
			'ş',
			's',
			'Š',
			'S',
			'š',
			's',
			'Ţ',
			'T',
			'ţ',
			't',
			'Ť',
			'T',
			'ť',
			't',
			'Ŧ',
			'T',
			'ŧ',
			't',
			'Ũ',
			'U',
			'ũ',
			'u',
			'Ū',
			'U',
			'ū',
			'u',
			'Ŭ',
			'U',
			'ŭ',
			'u',
			'Ů',
			'U',
			'ů',
			'u',
			'Ű',
			'U',
			'ű',
			'u',
			'Ų',
			'U',
			'ų',
			'u',
			'Ŵ',
			'W',
			'ŵ',
			'w',
			'Ŷ',
			'Y',
			'ŷ',
			'y',
			'Ÿ',
			'Y',
			'Ź',
			'Z',
			'ź',
			'z',
			'Ż',
			'Z',
			'ż',
			'z',
			'Ž',
			'Z',
			'ž',
			'z',
			'ƀ',
			'b',
			'Ɖ',
			'D',
			'Ƒ',
			'F',
			'ƒ',
			'f',
			'Ɨ',
			'I',
			'ƚ',
			'l',
			'Ɵ',
			'O',
			'Ơ',
			'O',
			'ơ',
			'o',
			'ƫ',
			't',
			'Ʈ',
			'T',
			'Ư',
			'U',
			'ư',
			'u',
			'ƶ',
			'z',
			'Ǎ',
			'A',
			'ǎ',
			'a',
			'Ǐ',
			'I',
			'ǐ',
			'i',
			'Ǒ',
			'O',
			'ǒ',
			'o',
			'Ǔ',
			'U',
			'ǔ',
			'u',
			'Ǖ',
			'U',
			'ǖ',
			'u',
			'Ǘ',
			'U',
			'ǘ',
			'u',
			'Ǚ',
			'U',
			'ǚ',
			'u',
			'Ǜ',
			'U',
			'ǜ',
			'u',
			'Ǟ',
			'A',
			'ǟ',
			'a',
			'Ǥ',
			'G',
			'ǥ',
			'g',
			'Ǧ',
			'G',
			'ǧ',
			'g',
			'Ǩ',
			'K',
			'ǩ',
			'k',
			'Ǫ',
			'O',
			'ǫ',
			'o',
			'Ǭ',
			'O',
			'ǭ',
			'o',
			'ǰ',
			'j',
			'ɡ',
			'g',
			'ʹ',
			'\'',
			'ʺ',
			'"',
			'ʼ',
			'\'',
			'˄',
			'^',
			'ˆ',
			'^',
			'ˈ',
			'\'',
			'ˉ',
			'?',
			'ˊ',
			'?',
			'ˋ',
			'`',
			'ˍ',
			'_',
			'˚',
			'?',
			'˜',
			'~',
			'̀',
			'`',
			'̂',
			'^',
			'̃',
			'~',
			'̎',
			'"',
			'̱',
			'_',
			'̲',
			'_',
			'\u2000',
			' ',
			'\u2001',
			' ',
			'\u2002',
			' ',
			'\u2003',
			' ',
			'\u2004',
			' ',
			'\u2005',
			' ',
			'\u2006',
			' ',
			'‐',
			'-',
			'‑',
			'-',
			'–',
			'-',
			'—',
			'-',
			'‘',
			'\'',
			'’',
			'\'',
			'‚',
			',',
			'“',
			'"',
			'”',
			'"',
			'„',
			'"',
			'†',
			'?',
			'‡',
			'?',
			'•',
			'.',
			'…',
			'.',
			'‰',
			'?',
			'′',
			'\'',
			'‵',
			'`',
			'‹',
			'<',
			'›',
			'>',
			'™',
			'T',
			'！',
			'!',
			'＂',
			'"',
			'＃',
			'#',
			'＄',
			'$',
			'％',
			'%',
			'＆',
			'&',
			'＇',
			'\'',
			'（',
			'(',
			'）',
			')',
			'＊',
			'*',
			'＋',
			'+',
			'，',
			',',
			'－',
			'-',
			'．',
			'.',
			'／',
			'/',
			'０',
			'0',
			'１',
			'1',
			'２',
			'2',
			'３',
			'3',
			'４',
			'4',
			'５',
			'5',
			'６',
			'6',
			'７',
			'7',
			'８',
			'8',
			'９',
			'9',
			'：',
			':',
			'；',
			';',
			'＜',
			'<',
			'＝',
			'=',
			'＞',
			'>',
			'？',
			'?',
			'＠',
			'@',
			'Ａ',
			'A',
			'Ｂ',
			'B',
			'Ｃ',
			'C',
			'Ｄ',
			'D',
			'Ｅ',
			'E',
			'Ｆ',
			'F',
			'Ｇ',
			'G',
			'Ｈ',
			'H',
			'Ｉ',
			'I',
			'Ｊ',
			'J',
			'Ｋ',
			'K',
			'Ｌ',
			'L',
			'Ｍ',
			'M',
			'Ｎ',
			'N',
			'Ｏ',
			'O',
			'Ｐ',
			'P',
			'Ｑ',
			'Q',
			'Ｒ',
			'R',
			'Ｓ',
			'S',
			'Ｔ',
			'T',
			'Ｕ',
			'U',
			'Ｖ',
			'V',
			'Ｗ',
			'W',
			'Ｘ',
			'X',
			'Ｙ',
			'Y',
			'Ｚ',
			'Z',
			'［',
			'[',
			'＼',
			'\\',
			'］',
			']',
			'＾',
			'^',
			'＿',
			'_',
			'｀',
			'`',
			'ａ',
			'a',
			'ｂ',
			'b',
			'ｃ',
			'c',
			'ｄ',
			'd',
			'ｅ',
			'e',
			'ｆ',
			'f',
			'ｇ',
			'g',
			'ｈ',
			'h',
			'ｉ',
			'i',
			'ｊ',
			'j',
			'ｋ',
			'k',
			'ｌ',
			'l',
			'ｍ',
			'm',
			'ｎ',
			'n',
			'ｏ',
			'o',
			'ｐ',
			'p',
			'ｑ',
			'q',
			'ｒ',
			'r',
			'ｓ',
			's',
			'ｔ',
			't',
			'ｕ',
			'u',
			'ｖ',
			'v',
			'ｗ',
			'w',
			'ｘ',
			'x',
			'ｙ',
			'y',
			'ｚ',
			'z',
			'｛',
			'{',
			'｜',
			'|',
			'｝',
			'}',
			'～',
			'~'
		};
	}
}
