using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using System.Security.Util;

namespace System.Security.Policy
{
	// Token: 0x02000348 RID: 840
	[ComVisible(true)]
	[Serializable]
	public sealed class Hash : EvidenceBase, ISerializable
	{
		// Token: 0x06002AA8 RID: 10920 RVA: 0x0009E5F0 File Offset: 0x0009C7F0
		[SecurityCritical]
		internal Hash(SerializationInfo info, StreamingContext context)
		{
			Dictionary<Type, byte[]> dictionary = info.GetValueNoThrow("Hashes", typeof(Dictionary<Type, byte[]>)) as Dictionary<Type, byte[]>;
			if (dictionary != null)
			{
				this.m_hashes = dictionary;
				return;
			}
			this.m_hashes = new Dictionary<Type, byte[]>();
			byte[] array = info.GetValueNoThrow("Md5", typeof(byte[])) as byte[];
			if (array != null)
			{
				this.m_hashes[typeof(MD5)] = array;
			}
			byte[] array2 = info.GetValueNoThrow("Sha1", typeof(byte[])) as byte[];
			if (array2 != null)
			{
				this.m_hashes[typeof(SHA1)] = array2;
			}
			byte[] array3 = info.GetValueNoThrow("RawData", typeof(byte[])) as byte[];
			if (array3 != null)
			{
				this.GenerateDefaultHashes(array3);
			}
		}

		// Token: 0x06002AA9 RID: 10921 RVA: 0x0009E6C4 File Offset: 0x0009C8C4
		public Hash(Assembly assembly)
		{
			if (assembly == null)
			{
				throw new ArgumentNullException("assembly");
			}
			if (assembly.IsDynamic)
			{
				throw new ArgumentException(Environment.GetResourceString("Security_CannotGenerateHash"), "assembly");
			}
			this.m_hashes = new Dictionary<Type, byte[]>();
			this.m_assembly = (assembly as RuntimeAssembly);
			if (this.m_assembly == null)
			{
				throw new ArgumentException(Environment.GetResourceString("Argument_MustBeRuntimeAssembly"), "assembly");
			}
		}

		// Token: 0x06002AAA RID: 10922 RVA: 0x0009E742 File Offset: 0x0009C942
		private Hash(Hash hash)
		{
			this.m_assembly = hash.m_assembly;
			this.m_rawData = hash.m_rawData;
			this.m_hashes = new Dictionary<Type, byte[]>(hash.m_hashes);
		}

		// Token: 0x06002AAB RID: 10923 RVA: 0x0009E774 File Offset: 0x0009C974
		private Hash(Type hashType, byte[] hashValue)
		{
			this.m_hashes = new Dictionary<Type, byte[]>();
			byte[] array = new byte[hashValue.Length];
			Array.Copy(hashValue, array, array.Length);
			this.m_hashes[hashType] = hashValue;
		}

		// Token: 0x06002AAC RID: 10924 RVA: 0x0009E7B2 File Offset: 0x0009C9B2
		public static Hash CreateSHA1(byte[] sha1)
		{
			if (sha1 == null)
			{
				throw new ArgumentNullException("sha1");
			}
			return new Hash(typeof(SHA1), sha1);
		}

		// Token: 0x06002AAD RID: 10925 RVA: 0x0009E7D2 File Offset: 0x0009C9D2
		public static Hash CreateSHA256(byte[] sha256)
		{
			if (sha256 == null)
			{
				throw new ArgumentNullException("sha256");
			}
			return new Hash(typeof(SHA256), sha256);
		}

		// Token: 0x06002AAE RID: 10926 RVA: 0x0009E7F2 File Offset: 0x0009C9F2
		public static Hash CreateMD5(byte[] md5)
		{
			if (md5 == null)
			{
				throw new ArgumentNullException("md5");
			}
			return new Hash(typeof(MD5), md5);
		}

		// Token: 0x06002AAF RID: 10927 RVA: 0x0009E812 File Offset: 0x0009CA12
		public override EvidenceBase Clone()
		{
			return new Hash(this);
		}

		// Token: 0x06002AB0 RID: 10928 RVA: 0x0009E81A File Offset: 0x0009CA1A
		[OnSerializing]
		private void OnSerializing(StreamingContext ctx)
		{
			this.GenerateDefaultHashes();
		}

		// Token: 0x06002AB1 RID: 10929 RVA: 0x0009E824 File Offset: 0x0009CA24
		[SecurityCritical]
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			this.GenerateDefaultHashes();
			byte[] value;
			if (this.m_hashes.TryGetValue(typeof(MD5), out value))
			{
				info.AddValue("Md5", value);
			}
			byte[] value2;
			if (this.m_hashes.TryGetValue(typeof(SHA1), out value2))
			{
				info.AddValue("Sha1", value2);
			}
			info.AddValue("RawData", null);
			info.AddValue("PEFile", IntPtr.Zero);
			info.AddValue("Hashes", this.m_hashes);
		}

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x06002AB2 RID: 10930 RVA: 0x0009E8B4 File Offset: 0x0009CAB4
		public byte[] SHA1
		{
			get
			{
				byte[] array = null;
				if (!this.m_hashes.TryGetValue(typeof(SHA1), out array))
				{
					array = this.GenerateHash(Hash.GetDefaultHashImplementationOrFallback(typeof(SHA1), typeof(SHA1)));
				}
				byte[] array2 = new byte[array.Length];
				Array.Copy(array, array2, array2.Length);
				return array2;
			}
		}

		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x06002AB3 RID: 10931 RVA: 0x0009E910 File Offset: 0x0009CB10
		public byte[] SHA256
		{
			get
			{
				byte[] array = null;
				if (!this.m_hashes.TryGetValue(typeof(SHA256), out array))
				{
					array = this.GenerateHash(Hash.GetDefaultHashImplementationOrFallback(typeof(SHA256), typeof(SHA256)));
				}
				byte[] array2 = new byte[array.Length];
				Array.Copy(array, array2, array2.Length);
				return array2;
			}
		}

		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x06002AB4 RID: 10932 RVA: 0x0009E96C File Offset: 0x0009CB6C
		public byte[] MD5
		{
			get
			{
				byte[] array = null;
				if (!this.m_hashes.TryGetValue(typeof(MD5), out array))
				{
					array = this.GenerateHash(Hash.GetDefaultHashImplementationOrFallback(typeof(MD5), typeof(MD5)));
				}
				byte[] array2 = new byte[array.Length];
				Array.Copy(array, array2, array2.Length);
				return array2;
			}
		}

		// Token: 0x06002AB5 RID: 10933 RVA: 0x0009E9C8 File Offset: 0x0009CBC8
		public byte[] GenerateHash(HashAlgorithm hashAlg)
		{
			if (hashAlg == null)
			{
				throw new ArgumentNullException("hashAlg");
			}
			byte[] array = this.GenerateHash(hashAlg.GetType());
			byte[] array2 = new byte[array.Length];
			Array.Copy(array, array2, array2.Length);
			return array2;
		}

		// Token: 0x06002AB6 RID: 10934 RVA: 0x0009EA04 File Offset: 0x0009CC04
		private byte[] GenerateHash(Type hashType)
		{
			Type hashIndexType = Hash.GetHashIndexType(hashType);
			byte[] array = null;
			if (!this.m_hashes.TryGetValue(hashIndexType, out array))
			{
				if (this.m_assembly == null)
				{
					throw new InvalidOperationException(Environment.GetResourceString("Security_CannotGenerateHash"));
				}
				array = Hash.GenerateHash(hashType, this.GetRawData());
				this.m_hashes[hashIndexType] = array;
			}
			return array;
		}

		// Token: 0x06002AB7 RID: 10935 RVA: 0x0009EA64 File Offset: 0x0009CC64
		private static byte[] GenerateHash(Type hashType, byte[] assemblyBytes)
		{
			byte[] result;
			using (HashAlgorithm hashAlgorithm = HashAlgorithm.Create(hashType.FullName))
			{
				result = hashAlgorithm.ComputeHash(assemblyBytes);
			}
			return result;
		}

		// Token: 0x06002AB8 RID: 10936 RVA: 0x0009EAA4 File Offset: 0x0009CCA4
		private void GenerateDefaultHashes()
		{
			if (this.m_assembly != null)
			{
				this.GenerateDefaultHashes(this.GetRawData());
			}
		}

		// Token: 0x06002AB9 RID: 10937 RVA: 0x0009EAC0 File Offset: 0x0009CCC0
		private void GenerateDefaultHashes(byte[] assemblyBytes)
		{
			Type[] array = new Type[]
			{
				Hash.GetHashIndexType(typeof(SHA1)),
				Hash.GetHashIndexType(typeof(SHA256)),
				Hash.GetHashIndexType(typeof(MD5))
			};
			foreach (Type type in array)
			{
				Type defaultHashImplementation = Hash.GetDefaultHashImplementation(type);
				if (defaultHashImplementation != null && !this.m_hashes.ContainsKey(type))
				{
					this.m_hashes[type] = Hash.GenerateHash(defaultHashImplementation, assemblyBytes);
				}
			}
		}

		// Token: 0x06002ABA RID: 10938 RVA: 0x0009EB54 File Offset: 0x0009CD54
		private static Type GetDefaultHashImplementationOrFallback(Type hashAlgorithm, Type fallbackImplementation)
		{
			Type defaultHashImplementation = Hash.GetDefaultHashImplementation(hashAlgorithm);
			if (!(defaultHashImplementation != null))
			{
				return fallbackImplementation;
			}
			return defaultHashImplementation;
		}

		// Token: 0x06002ABB RID: 10939 RVA: 0x0009EB74 File Offset: 0x0009CD74
		private static Type GetDefaultHashImplementation(Type hashAlgorithm)
		{
			if (hashAlgorithm.IsAssignableFrom(typeof(MD5)))
			{
				if (!CryptoConfig.AllowOnlyFipsAlgorithms)
				{
					return typeof(MD5CryptoServiceProvider);
				}
				return null;
			}
			else
			{
				if (hashAlgorithm.IsAssignableFrom(typeof(SHA256)))
				{
					return Type.GetType("System.Security.Cryptography.SHA256CryptoServiceProvider, System.Core, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089");
				}
				return hashAlgorithm;
			}
		}

		// Token: 0x06002ABC RID: 10940 RVA: 0x0009EBC8 File Offset: 0x0009CDC8
		private static Type GetHashIndexType(Type hashType)
		{
			Type type = hashType;
			while (type != null && type.BaseType != typeof(HashAlgorithm))
			{
				type = type.BaseType;
			}
			if (type == null)
			{
				type = typeof(HashAlgorithm);
			}
			return type;
		}

		// Token: 0x06002ABD RID: 10941 RVA: 0x0009EC18 File Offset: 0x0009CE18
		private byte[] GetRawData()
		{
			byte[] array = null;
			if (this.m_assembly != null)
			{
				if (this.m_rawData != null)
				{
					array = (this.m_rawData.Target as byte[]);
				}
				if (array == null)
				{
					array = this.m_assembly.GetRawBytes();
					this.m_rawData = new WeakReference(array);
				}
			}
			return array;
		}

		// Token: 0x06002ABE RID: 10942 RVA: 0x0009EC6C File Offset: 0x0009CE6C
		private SecurityElement ToXml()
		{
			this.GenerateDefaultHashes();
			SecurityElement securityElement = new SecurityElement("System.Security.Policy.Hash");
			securityElement.AddAttribute("version", "2");
			foreach (KeyValuePair<Type, byte[]> keyValuePair in this.m_hashes)
			{
				SecurityElement securityElement2 = new SecurityElement("hash");
				securityElement2.AddAttribute("algorithm", keyValuePair.Key.Name);
				securityElement2.AddAttribute("value", Hex.EncodeHexString(keyValuePair.Value));
				securityElement.AddChild(securityElement2);
			}
			return securityElement;
		}

		// Token: 0x06002ABF RID: 10943 RVA: 0x0009ED1C File Offset: 0x0009CF1C
		public override string ToString()
		{
			return this.ToXml().ToString();
		}

		// Token: 0x040010F5 RID: 4341
		private RuntimeAssembly m_assembly;

		// Token: 0x040010F6 RID: 4342
		private Dictionary<Type, byte[]> m_hashes;

		// Token: 0x040010F7 RID: 4343
		private WeakReference m_rawData;
	}
}
