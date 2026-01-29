using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x0200023C RID: 572
	internal static class CapiNative
	{
		// Token: 0x06002092 RID: 8338 RVA: 0x0007258C File Offset: 0x0007078C
		[SecurityCritical]
		internal static SafeCspHandle AcquireCsp(string keyContainer, string providerName, CapiNative.ProviderType providerType, CapiNative.CryptAcquireContextFlags flags)
		{
			if ((flags & CapiNative.CryptAcquireContextFlags.VerifyContext) == CapiNative.CryptAcquireContextFlags.VerifyContext && (flags & CapiNative.CryptAcquireContextFlags.MachineKeyset) == CapiNative.CryptAcquireContextFlags.MachineKeyset)
			{
				flags &= ~CapiNative.CryptAcquireContextFlags.MachineKeyset;
			}
			SafeCspHandle result = null;
			if (!CapiNative.UnsafeNativeMethods.CryptAcquireContext(out result, keyContainer, providerName, providerType, flags))
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			return result;
		}

		// Token: 0x06002093 RID: 8339 RVA: 0x000725D0 File Offset: 0x000707D0
		[SecurityCritical]
		internal static SafeCspHashHandle CreateHashAlgorithm(SafeCspHandle cspHandle, CapiNative.AlgorithmID algorithm)
		{
			SafeCspHashHandle result = null;
			if (!CapiNative.UnsafeNativeMethods.CryptCreateHash(cspHandle, algorithm, IntPtr.Zero, 0, out result))
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			return result;
		}

		// Token: 0x06002094 RID: 8340 RVA: 0x000725FC File Offset: 0x000707FC
		[SecurityCritical]
		internal static void GenerateRandomBytes(SafeCspHandle cspHandle, byte[] buffer)
		{
			if (!CapiNative.UnsafeNativeMethods.CryptGenRandom(cspHandle, buffer.Length, buffer))
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
		}

		// Token: 0x06002095 RID: 8341 RVA: 0x00072618 File Offset: 0x00070818
		[SecurityCritical]
		internal unsafe static void GenerateRandomBytes(SafeCspHandle cspHandle, byte[] buffer, int offset, int count)
		{
			fixed (byte* ptr = &buffer[offset])
			{
				byte* pbBuffer = ptr;
				if (!CapiNative.UnsafeNativeMethods.CryptGenRandom(cspHandle, count, pbBuffer))
				{
					throw new CryptographicException(Marshal.GetLastWin32Error());
				}
			}
		}

		// Token: 0x06002096 RID: 8342 RVA: 0x00072648 File Offset: 0x00070848
		[SecurityCritical]
		internal static int GetHashPropertyInt32(SafeCspHashHandle hashHandle, CapiNative.HashProperty property)
		{
			byte[] hashProperty = CapiNative.GetHashProperty(hashHandle, property);
			if (hashProperty.Length != 4)
			{
				return 0;
			}
			return BitConverter.ToInt32(hashProperty, 0);
		}

		// Token: 0x06002097 RID: 8343 RVA: 0x0007266C File Offset: 0x0007086C
		[SecurityCritical]
		internal static byte[] GetHashProperty(SafeCspHashHandle hashHandle, CapiNative.HashProperty property)
		{
			int num = 0;
			byte[] array = null;
			if (!CapiNative.UnsafeNativeMethods.CryptGetHashParam(hashHandle, property, array, ref num, 0))
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				if (lastWin32Error != 234)
				{
					throw new CryptographicException(lastWin32Error);
				}
			}
			array = new byte[num];
			if (!CapiNative.UnsafeNativeMethods.CryptGetHashParam(hashHandle, property, array, ref num, 0))
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			return array;
		}

		// Token: 0x06002098 RID: 8344 RVA: 0x000726C0 File Offset: 0x000708C0
		[SecurityCritical]
		internal static int GetKeyPropertyInt32(SafeCspKeyHandle keyHandle, CapiNative.KeyProperty property)
		{
			byte[] keyProperty = CapiNative.GetKeyProperty(keyHandle, property);
			if (keyProperty.Length != 4)
			{
				return 0;
			}
			return BitConverter.ToInt32(keyProperty, 0);
		}

		// Token: 0x06002099 RID: 8345 RVA: 0x000726E4 File Offset: 0x000708E4
		[SecurityCritical]
		internal static byte[] GetKeyProperty(SafeCspKeyHandle keyHandle, CapiNative.KeyProperty property)
		{
			int num = 0;
			byte[] array = null;
			if (!CapiNative.UnsafeNativeMethods.CryptGetKeyParam(keyHandle, property, array, ref num, 0))
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				if (lastWin32Error != 234)
				{
					throw new CryptographicException(lastWin32Error);
				}
			}
			array = new byte[num];
			if (!CapiNative.UnsafeNativeMethods.CryptGetKeyParam(keyHandle, property, array, ref num, 0))
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			return array;
		}

		// Token: 0x0600209A RID: 8346 RVA: 0x00072737 File Offset: 0x00070937
		[SecurityCritical]
		internal static void SetHashProperty(SafeCspHashHandle hashHandle, CapiNative.HashProperty property, byte[] value)
		{
			if (!CapiNative.UnsafeNativeMethods.CryptSetHashParam(hashHandle, property, value, 0))
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
		}

		// Token: 0x0600209B RID: 8347 RVA: 0x00072750 File Offset: 0x00070950
		[SecurityCritical]
		internal static bool VerifySignature(SafeCspHandle cspHandle, SafeCspKeyHandle keyHandle, CapiNative.AlgorithmID signatureAlgorithm, CapiNative.AlgorithmID hashAlgorithm, byte[] hashValue, byte[] signature)
		{
			byte[] array = new byte[signature.Length];
			Array.Copy(signature, array, array.Length);
			Array.Reverse(array);
			bool result;
			using (SafeCspHashHandle safeCspHashHandle = CapiNative.CreateHashAlgorithm(cspHandle, hashAlgorithm))
			{
				if (hashValue.Length != CapiNative.GetHashPropertyInt32(safeCspHashHandle, CapiNative.HashProperty.HashSize))
				{
					throw new CryptographicException(-2146893822);
				}
				CapiNative.SetHashProperty(safeCspHashHandle, CapiNative.HashProperty.HashValue, hashValue);
				if (CapiNative.UnsafeNativeMethods.CryptVerifySignature(safeCspHashHandle, array, array.Length, keyHandle, null, 0))
				{
					result = true;
				}
				else
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					if (lastWin32Error != -2146893818)
					{
						throw new CryptographicException(lastWin32Error);
					}
					result = false;
				}
			}
			return result;
		}

		// Token: 0x02000B06 RID: 2822
		internal enum AlgorithmClass
		{
			// Token: 0x04003288 RID: 12936
			Any,
			// Token: 0x04003289 RID: 12937
			Signature = 8192,
			// Token: 0x0400328A RID: 12938
			Hash = 32768,
			// Token: 0x0400328B RID: 12939
			KeyExchange = 40960
		}

		// Token: 0x02000B07 RID: 2823
		internal enum AlgorithmType
		{
			// Token: 0x0400328D RID: 12941
			Any,
			// Token: 0x0400328E RID: 12942
			Rsa = 1024
		}

		// Token: 0x02000B08 RID: 2824
		internal enum AlgorithmSubId
		{
			// Token: 0x04003290 RID: 12944
			Any,
			// Token: 0x04003291 RID: 12945
			RsaAny = 0,
			// Token: 0x04003292 RID: 12946
			Sha1 = 4,
			// Token: 0x04003293 RID: 12947
			Sha256 = 12,
			// Token: 0x04003294 RID: 12948
			Sha384,
			// Token: 0x04003295 RID: 12949
			Sha512
		}

		// Token: 0x02000B09 RID: 2825
		internal enum AlgorithmID
		{
			// Token: 0x04003297 RID: 12951
			None,
			// Token: 0x04003298 RID: 12952
			RsaSign = 9216,
			// Token: 0x04003299 RID: 12953
			RsaKeyExchange = 41984,
			// Token: 0x0400329A RID: 12954
			Sha1 = 32772,
			// Token: 0x0400329B RID: 12955
			Sha256 = 32780,
			// Token: 0x0400329C RID: 12956
			Sha384,
			// Token: 0x0400329D RID: 12957
			Sha512
		}

		// Token: 0x02000B0A RID: 2826
		[Flags]
		internal enum CryptAcquireContextFlags
		{
			// Token: 0x0400329F RID: 12959
			None = 0,
			// Token: 0x040032A0 RID: 12960
			NewKeyset = 8,
			// Token: 0x040032A1 RID: 12961
			DeleteKeyset = 16,
			// Token: 0x040032A2 RID: 12962
			MachineKeyset = 32,
			// Token: 0x040032A3 RID: 12963
			Silent = 64,
			// Token: 0x040032A4 RID: 12964
			VerifyContext = -268435456
		}

		// Token: 0x02000B0B RID: 2827
		internal enum ErrorCode
		{
			// Token: 0x040032A6 RID: 12966
			Ok,
			// Token: 0x040032A7 RID: 12967
			MoreData = 234,
			// Token: 0x040032A8 RID: 12968
			BadHash = -2146893822,
			// Token: 0x040032A9 RID: 12969
			BadData = -2146893819,
			// Token: 0x040032AA RID: 12970
			BadSignature,
			// Token: 0x040032AB RID: 12971
			NoKey = -2146893811
		}

		// Token: 0x02000B0C RID: 2828
		internal enum HashProperty
		{
			// Token: 0x040032AD RID: 12973
			None,
			// Token: 0x040032AE RID: 12974
			HashValue = 2,
			// Token: 0x040032AF RID: 12975
			HashSize = 4
		}

		// Token: 0x02000B0D RID: 2829
		[Flags]
		internal enum KeyGenerationFlags
		{
			// Token: 0x040032B1 RID: 12977
			None = 0,
			// Token: 0x040032B2 RID: 12978
			Exportable = 1,
			// Token: 0x040032B3 RID: 12979
			UserProtected = 2,
			// Token: 0x040032B4 RID: 12980
			Archivable = 16384
		}

		// Token: 0x02000B0E RID: 2830
		internal enum KeyProperty
		{
			// Token: 0x040032B6 RID: 12982
			None,
			// Token: 0x040032B7 RID: 12983
			AlgorithmID = 7,
			// Token: 0x040032B8 RID: 12984
			KeyLength = 9
		}

		// Token: 0x02000B0F RID: 2831
		internal enum KeySpec
		{
			// Token: 0x040032BA RID: 12986
			KeyExchange = 1,
			// Token: 0x040032BB RID: 12987
			Signature
		}

		// Token: 0x02000B10 RID: 2832
		internal static class ProviderNames
		{
			// Token: 0x040032BC RID: 12988
			internal const string MicrosoftEnhanced = "Microsoft Enhanced Cryptographic Provider v1.0";
		}

		// Token: 0x02000B11 RID: 2833
		internal enum ProviderType
		{
			// Token: 0x040032BE RID: 12990
			RsaFull = 1
		}

		// Token: 0x02000B12 RID: 2834
		[SecurityCritical]
		internal static class UnsafeNativeMethods
		{
			// Token: 0x06006A4D RID: 27213
			[DllImport("advapi32", CharSet = CharSet.Unicode, SetLastError = true)]
			[return: MarshalAs(UnmanagedType.Bool)]
			internal static extern bool CryptAcquireContext(out SafeCspHandle phProv, string pszContainer, string pszProvider, CapiNative.ProviderType dwProvType, CapiNative.CryptAcquireContextFlags dwFlags);

			// Token: 0x06006A4E RID: 27214
			[DllImport("advapi32", SetLastError = true)]
			[return: MarshalAs(UnmanagedType.Bool)]
			internal static extern bool CryptCreateHash(SafeCspHandle hProv, CapiNative.AlgorithmID Algid, IntPtr hKey, int dwFlags, out SafeCspHashHandle phHash);

			// Token: 0x06006A4F RID: 27215
			[DllImport("advapi32", SetLastError = true)]
			[return: MarshalAs(UnmanagedType.Bool)]
			internal static extern bool CryptGenKey(SafeCspHandle hProv, int Algid, uint dwFlags, out SafeCspKeyHandle phKey);

			// Token: 0x06006A50 RID: 27216
			[DllImport("advapi32", SetLastError = true)]
			[return: MarshalAs(UnmanagedType.Bool)]
			internal static extern bool CryptGenRandom(SafeCspHandle hProv, int dwLen, [MarshalAs(UnmanagedType.LPArray)] [In] [Out] byte[] pbBuffer);

			// Token: 0x06006A51 RID: 27217
			[DllImport("advapi32", SetLastError = true)]
			[return: MarshalAs(UnmanagedType.Bool)]
			internal unsafe static extern bool CryptGenRandom(SafeCspHandle hProv, int dwLen, byte* pbBuffer);

			// Token: 0x06006A52 RID: 27218
			[DllImport("advapi32", SetLastError = true)]
			[return: MarshalAs(UnmanagedType.Bool)]
			internal static extern bool CryptGetHashParam(SafeCspHashHandle hHash, CapiNative.HashProperty dwParam, [MarshalAs(UnmanagedType.LPArray)] [In] [Out] byte[] pbData, [In] [Out] ref int pdwDataLen, int dwFlags);

			// Token: 0x06006A53 RID: 27219
			[DllImport("advapi32", SetLastError = true)]
			[return: MarshalAs(UnmanagedType.Bool)]
			internal static extern bool CryptGetKeyParam(SafeCspKeyHandle hKey, CapiNative.KeyProperty dwParam, [MarshalAs(UnmanagedType.LPArray)] [In] [Out] byte[] pbData, [In] [Out] ref int pdwDataLen, int dwFlags);

			// Token: 0x06006A54 RID: 27220
			[DllImport("advapi32", SetLastError = true)]
			[return: MarshalAs(UnmanagedType.Bool)]
			internal static extern bool CryptImportKey(SafeCspHandle hProv, [MarshalAs(UnmanagedType.LPArray)] [In] byte[] pbData, int pdwDataLen, IntPtr hPubKey, CapiNative.KeyGenerationFlags dwFlags, out SafeCspKeyHandle phKey);

			// Token: 0x06006A55 RID: 27221
			[DllImport("advapi32", SetLastError = true)]
			[return: MarshalAs(UnmanagedType.Bool)]
			internal static extern bool CryptSetHashParam(SafeCspHashHandle hHash, CapiNative.HashProperty dwParam, [MarshalAs(UnmanagedType.LPArray)] [In] byte[] pbData, int dwFlags);

			// Token: 0x06006A56 RID: 27222
			[DllImport("advapi32", CharSet = CharSet.Unicode, SetLastError = true)]
			[return: MarshalAs(UnmanagedType.Bool)]
			internal static extern bool CryptVerifySignature(SafeCspHashHandle hHash, [MarshalAs(UnmanagedType.LPArray)] [In] byte[] pbSignature, int dwSigLen, SafeCspKeyHandle hPubKey, string sDescription, int dwFlags);
		}
	}
}
