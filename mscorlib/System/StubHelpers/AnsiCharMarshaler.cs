using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;

namespace System.StubHelpers
{
	// Token: 0x0200055F RID: 1375
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
	internal static class AnsiCharMarshaler
	{
		// Token: 0x06004199 RID: 16793 RVA: 0x000F46DC File Offset: 0x000F28DC
		[SecurityCritical]
		internal unsafe static byte[] DoAnsiConversion(string str, bool fBestFit, bool fThrowOnUnmappableChar, out int cbLength)
		{
			byte[] array = new byte[(str.Length + 1) * Marshal.SystemMaxDBCSCharSize];
			byte[] array2;
			byte* pbNativeBuffer;
			if ((array2 = array) == null || array2.Length == 0)
			{
				pbNativeBuffer = null;
			}
			else
			{
				pbNativeBuffer = &array2[0];
			}
			cbLength = str.ConvertToAnsi(pbNativeBuffer, array.Length, fBestFit, fThrowOnUnmappableChar);
			array2 = null;
			return array;
		}

		// Token: 0x0600419A RID: 16794 RVA: 0x000F4728 File Offset: 0x000F2928
		[SecurityCritical]
		internal unsafe static byte ConvertToNative(char managedChar, bool fBestFit, bool fThrowOnUnmappableChar)
		{
			int num = 2 * Marshal.SystemMaxDBCSCharSize;
			byte* ptr = stackalloc byte[(UIntPtr)num];
			int num2 = managedChar.ToString().ConvertToAnsi(ptr, num, fBestFit, fThrowOnUnmappableChar);
			return *ptr;
		}

		// Token: 0x0600419B RID: 16795 RVA: 0x000F4758 File Offset: 0x000F2958
		internal static char ConvertToManaged(byte nativeChar)
		{
			byte[] bytes = new byte[]
			{
				nativeChar
			};
			string @string = Encoding.Default.GetString(bytes);
			return @string[0];
		}
	}
}
