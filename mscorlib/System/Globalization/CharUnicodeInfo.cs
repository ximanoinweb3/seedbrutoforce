using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Globalization
{
	// Token: 0x02000379 RID: 889
	[__DynamicallyInvokable]
	public static class CharUnicodeInfo
	{
		// Token: 0x06002CC3 RID: 11459 RVA: 0x000AB130 File Offset: 0x000A9330
		[SecuritySafeCritical]
		private unsafe static bool InitTable()
		{
			byte* globalizationResourceBytePtr = GlobalizationAssembly.GetGlobalizationResourceBytePtr(typeof(CharUnicodeInfo).Assembly, "charinfo.nlp");
			CharUnicodeInfo.UnicodeDataHeader* ptr = (CharUnicodeInfo.UnicodeDataHeader*)globalizationResourceBytePtr;
			CharUnicodeInfo.s_pCategoryLevel1Index = (ushort*)(globalizationResourceBytePtr + ptr->OffsetToCategoriesIndex);
			CharUnicodeInfo.s_pCategoriesValue = globalizationResourceBytePtr + ptr->OffsetToCategoriesValue;
			CharUnicodeInfo.s_pNumericLevel1Index = (ushort*)(globalizationResourceBytePtr + ptr->OffsetToNumbericIndex);
			CharUnicodeInfo.s_pNumericValues = globalizationResourceBytePtr + ptr->OffsetToNumbericValue;
			CharUnicodeInfo.s_pDigitValues = (CharUnicodeInfo.DigitValues*)(globalizationResourceBytePtr + ptr->OffsetToDigitValue);
			return true;
		}

		// Token: 0x06002CC4 RID: 11460 RVA: 0x000AB1A0 File Offset: 0x000A93A0
		internal static int InternalConvertToUtf32(string s, int index)
		{
			if (index < s.Length - 1)
			{
				int num = (int)(s[index] - '\ud800');
				if (num >= 0 && num <= 1023)
				{
					int num2 = (int)(s[index + 1] - '\udc00');
					if (num2 >= 0 && num2 <= 1023)
					{
						return num * 1024 + num2 + 65536;
					}
				}
			}
			return (int)s[index];
		}

		// Token: 0x06002CC5 RID: 11461 RVA: 0x000AB208 File Offset: 0x000A9408
		internal static int InternalConvertToUtf32(string s, int index, out int charLength)
		{
			charLength = 1;
			if (index < s.Length - 1)
			{
				int num = (int)(s[index] - '\ud800');
				if (num >= 0 && num <= 1023)
				{
					int num2 = (int)(s[index + 1] - '\udc00');
					if (num2 >= 0 && num2 <= 1023)
					{
						charLength++;
						return num * 1024 + num2 + 65536;
					}
				}
			}
			return (int)s[index];
		}

		// Token: 0x06002CC6 RID: 11462 RVA: 0x000AB278 File Offset: 0x000A9478
		internal static bool IsWhiteSpace(string s, int index)
		{
			UnicodeCategory unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(s, index);
			return unicodeCategory - UnicodeCategory.SpaceSeparator <= 2;
		}

		// Token: 0x06002CC7 RID: 11463 RVA: 0x000AB298 File Offset: 0x000A9498
		internal static bool IsWhiteSpace(char c)
		{
			UnicodeCategory unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
			return unicodeCategory - UnicodeCategory.SpaceSeparator <= 2;
		}

		// Token: 0x06002CC8 RID: 11464 RVA: 0x000AB2B8 File Offset: 0x000A94B8
		[SecuritySafeCritical]
		internal unsafe static double InternalGetNumericValue(int ch)
		{
			ushort num = CharUnicodeInfo.s_pNumericLevel1Index[ch >> 8];
			num = CharUnicodeInfo.s_pNumericLevel1Index[(int)num + (ch >> 4 & 15)];
			byte* ptr = (byte*)(CharUnicodeInfo.s_pNumericLevel1Index + num);
			byte* ptr2 = CharUnicodeInfo.s_pNumericValues + ptr[ch & 15] * 8;
			if (ptr2 % 8L != null)
			{
				double result;
				byte* dest = (byte*)(&result);
				Buffer.Memcpy(dest, ptr2, 8);
				return result;
			}
			return *(double*)(CharUnicodeInfo.s_pNumericValues + (IntPtr)ptr[ch & 15] * 8);
		}

		// Token: 0x06002CC9 RID: 11465 RVA: 0x000AB32C File Offset: 0x000A952C
		[SecuritySafeCritical]
		internal unsafe static CharUnicodeInfo.DigitValues* InternalGetDigitValues(int ch)
		{
			ushort num = CharUnicodeInfo.s_pNumericLevel1Index[ch >> 8];
			num = CharUnicodeInfo.s_pNumericLevel1Index[(int)num + (ch >> 4 & 15)];
			byte* ptr = (byte*)(CharUnicodeInfo.s_pNumericLevel1Index + num);
			return CharUnicodeInfo.s_pDigitValues + ptr[ch & 15];
		}

		// Token: 0x06002CCA RID: 11466 RVA: 0x000AB37C File Offset: 0x000A957C
		[SecuritySafeCritical]
		internal unsafe static sbyte InternalGetDecimalDigitValue(int ch)
		{
			return CharUnicodeInfo.InternalGetDigitValues(ch)->decimalDigit;
		}

		// Token: 0x06002CCB RID: 11467 RVA: 0x000AB389 File Offset: 0x000A9589
		[SecuritySafeCritical]
		internal unsafe static sbyte InternalGetDigitValue(int ch)
		{
			return CharUnicodeInfo.InternalGetDigitValues(ch)->digit;
		}

		// Token: 0x06002CCC RID: 11468 RVA: 0x000AB396 File Offset: 0x000A9596
		[__DynamicallyInvokable]
		public static double GetNumericValue(char ch)
		{
			return CharUnicodeInfo.InternalGetNumericValue((int)ch);
		}

		// Token: 0x06002CCD RID: 11469 RVA: 0x000AB39E File Offset: 0x000A959E
		[__DynamicallyInvokable]
		public static double GetNumericValue(string s, int index)
		{
			if (s == null)
			{
				throw new ArgumentNullException("s");
			}
			if (index < 0 || index >= s.Length)
			{
				throw new ArgumentOutOfRangeException("index", Environment.GetResourceString("ArgumentOutOfRange_Index"));
			}
			return CharUnicodeInfo.InternalGetNumericValue(CharUnicodeInfo.InternalConvertToUtf32(s, index));
		}

		// Token: 0x06002CCE RID: 11470 RVA: 0x000AB3DC File Offset: 0x000A95DC
		public static int GetDecimalDigitValue(char ch)
		{
			return (int)CharUnicodeInfo.InternalGetDecimalDigitValue((int)ch);
		}

		// Token: 0x06002CCF RID: 11471 RVA: 0x000AB3E4 File Offset: 0x000A95E4
		public static int GetDecimalDigitValue(string s, int index)
		{
			if (s == null)
			{
				throw new ArgumentNullException("s");
			}
			if (index < 0 || index >= s.Length)
			{
				throw new ArgumentOutOfRangeException("index", Environment.GetResourceString("ArgumentOutOfRange_Index"));
			}
			return (int)CharUnicodeInfo.InternalGetDecimalDigitValue(CharUnicodeInfo.InternalConvertToUtf32(s, index));
		}

		// Token: 0x06002CD0 RID: 11472 RVA: 0x000AB422 File Offset: 0x000A9622
		public static int GetDigitValue(char ch)
		{
			return (int)CharUnicodeInfo.InternalGetDigitValue((int)ch);
		}

		// Token: 0x06002CD1 RID: 11473 RVA: 0x000AB42A File Offset: 0x000A962A
		public static int GetDigitValue(string s, int index)
		{
			if (s == null)
			{
				throw new ArgumentNullException("s");
			}
			if (index < 0 || index >= s.Length)
			{
				throw new ArgumentOutOfRangeException("index", Environment.GetResourceString("ArgumentOutOfRange_Index"));
			}
			return (int)CharUnicodeInfo.InternalGetDigitValue(CharUnicodeInfo.InternalConvertToUtf32(s, index));
		}

		// Token: 0x06002CD2 RID: 11474 RVA: 0x000AB468 File Offset: 0x000A9668
		[__DynamicallyInvokable]
		public static UnicodeCategory GetUnicodeCategory(char ch)
		{
			return CharUnicodeInfo.InternalGetUnicodeCategory((int)ch);
		}

		// Token: 0x06002CD3 RID: 11475 RVA: 0x000AB470 File Offset: 0x000A9670
		[__DynamicallyInvokable]
		public static UnicodeCategory GetUnicodeCategory(string s, int index)
		{
			if (s == null)
			{
				throw new ArgumentNullException("s");
			}
			if (index >= s.Length)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return CharUnicodeInfo.InternalGetUnicodeCategory(s, index);
		}

		// Token: 0x06002CD4 RID: 11476 RVA: 0x000AB49B File Offset: 0x000A969B
		internal static UnicodeCategory InternalGetUnicodeCategory(int ch)
		{
			return (UnicodeCategory)CharUnicodeInfo.InternalGetCategoryValue(ch, 0);
		}

		// Token: 0x06002CD5 RID: 11477 RVA: 0x000AB4A4 File Offset: 0x000A96A4
		[SecuritySafeCritical]
		internal unsafe static byte InternalGetCategoryValue(int ch, int offset)
		{
			ushort num = CharUnicodeInfo.s_pCategoryLevel1Index[ch >> 8];
			num = CharUnicodeInfo.s_pCategoryLevel1Index[(int)num + (ch >> 4 & 15)];
			byte* ptr = (byte*)(CharUnicodeInfo.s_pCategoryLevel1Index + num);
			byte b = ptr[ch & 15];
			return CharUnicodeInfo.s_pCategoriesValue[(int)(b * 2) + offset];
		}

		// Token: 0x06002CD6 RID: 11478 RVA: 0x000AB4F4 File Offset: 0x000A96F4
		internal static BidiCategory GetBidiCategory(string s, int index)
		{
			if (s == null)
			{
				throw new ArgumentNullException("s");
			}
			if (index >= s.Length)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return (BidiCategory)CharUnicodeInfo.InternalGetCategoryValue(CharUnicodeInfo.InternalConvertToUtf32(s, index), 1);
		}

		// Token: 0x06002CD7 RID: 11479 RVA: 0x000AB525 File Offset: 0x000A9725
		internal static UnicodeCategory InternalGetUnicodeCategory(string value, int index)
		{
			return CharUnicodeInfo.InternalGetUnicodeCategory(CharUnicodeInfo.InternalConvertToUtf32(value, index));
		}

		// Token: 0x06002CD8 RID: 11480 RVA: 0x000AB533 File Offset: 0x000A9733
		internal static UnicodeCategory InternalGetUnicodeCategory(string str, int index, out int charLength)
		{
			return CharUnicodeInfo.InternalGetUnicodeCategory(CharUnicodeInfo.InternalConvertToUtf32(str, index, out charLength));
		}

		// Token: 0x06002CD9 RID: 11481 RVA: 0x000AB542 File Offset: 0x000A9742
		internal static bool IsCombiningCategory(UnicodeCategory uc)
		{
			return uc == UnicodeCategory.NonSpacingMark || uc == UnicodeCategory.SpacingCombiningMark || uc == UnicodeCategory.EnclosingMark;
		}

		// Token: 0x04001244 RID: 4676
		internal const char HIGH_SURROGATE_START = '\ud800';

		// Token: 0x04001245 RID: 4677
		internal const char HIGH_SURROGATE_END = '\udbff';

		// Token: 0x04001246 RID: 4678
		internal const char LOW_SURROGATE_START = '\udc00';

		// Token: 0x04001247 RID: 4679
		internal const char LOW_SURROGATE_END = '\udfff';

		// Token: 0x04001248 RID: 4680
		internal const int UNICODE_CATEGORY_OFFSET = 0;

		// Token: 0x04001249 RID: 4681
		internal const int BIDI_CATEGORY_OFFSET = 1;

		// Token: 0x0400124A RID: 4682
		private static bool s_initialized = CharUnicodeInfo.InitTable();

		// Token: 0x0400124B RID: 4683
		[SecurityCritical]
		private unsafe static ushort* s_pCategoryLevel1Index;

		// Token: 0x0400124C RID: 4684
		[SecurityCritical]
		private unsafe static byte* s_pCategoriesValue;

		// Token: 0x0400124D RID: 4685
		[SecurityCritical]
		private unsafe static ushort* s_pNumericLevel1Index;

		// Token: 0x0400124E RID: 4686
		[SecurityCritical]
		private unsafe static byte* s_pNumericValues;

		// Token: 0x0400124F RID: 4687
		[SecurityCritical]
		private unsafe static CharUnicodeInfo.DigitValues* s_pDigitValues;

		// Token: 0x04001250 RID: 4688
		internal const string UNICODE_INFO_FILE_NAME = "charinfo.nlp";

		// Token: 0x04001251 RID: 4689
		internal const int UNICODE_PLANE01_START = 65536;

		// Token: 0x02000B33 RID: 2867
		[StructLayout(LayoutKind.Explicit)]
		internal struct UnicodeDataHeader
		{
			// Token: 0x04003361 RID: 13153
			[FieldOffset(0)]
			internal char TableName;

			// Token: 0x04003362 RID: 13154
			[FieldOffset(32)]
			internal ushort version;

			// Token: 0x04003363 RID: 13155
			[FieldOffset(40)]
			internal uint OffsetToCategoriesIndex;

			// Token: 0x04003364 RID: 13156
			[FieldOffset(44)]
			internal uint OffsetToCategoriesValue;

			// Token: 0x04003365 RID: 13157
			[FieldOffset(48)]
			internal uint OffsetToNumbericIndex;

			// Token: 0x04003366 RID: 13158
			[FieldOffset(52)]
			internal uint OffsetToDigitValue;

			// Token: 0x04003367 RID: 13159
			[FieldOffset(56)]
			internal uint OffsetToNumbericValue;
		}

		// Token: 0x02000B34 RID: 2868
		[StructLayout(LayoutKind.Sequential, Pack = 2)]
		internal struct DigitValues
		{
			// Token: 0x04003368 RID: 13160
			internal sbyte decimalDigit;

			// Token: 0x04003369 RID: 13161
			internal sbyte digit;
		}
	}
}
