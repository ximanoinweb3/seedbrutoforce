using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace System.Security.Permissions
{
	// Token: 0x020002E8 RID: 744
	[ComVisible(true)]
	[Serializable]
	public sealed class KeyContainerPermissionAccessEntry
	{
		// Token: 0x06002690 RID: 9872 RVA: 0x0008BCEA File Offset: 0x00089EEA
		internal KeyContainerPermissionAccessEntry(KeyContainerPermissionAccessEntry accessEntry) : this(accessEntry.KeyStore, accessEntry.ProviderName, accessEntry.ProviderType, accessEntry.KeyContainerName, accessEntry.KeySpec, accessEntry.Flags)
		{
		}

		// Token: 0x06002691 RID: 9873 RVA: 0x0008BD16 File Offset: 0x00089F16
		public KeyContainerPermissionAccessEntry(string keyContainerName, KeyContainerPermissionFlags flags) : this(null, null, -1, keyContainerName, -1, flags)
		{
		}

		// Token: 0x06002692 RID: 9874 RVA: 0x0008BD24 File Offset: 0x00089F24
		public KeyContainerPermissionAccessEntry(CspParameters parameters, KeyContainerPermissionFlags flags) : this(((parameters.Flags & CspProviderFlags.UseMachineKeyStore) == CspProviderFlags.UseMachineKeyStore) ? "Machine" : "User", parameters.ProviderName, parameters.ProviderType, parameters.KeyContainerName, parameters.KeyNumber, flags)
		{
		}

		// Token: 0x06002693 RID: 9875 RVA: 0x0008BD5C File Offset: 0x00089F5C
		public KeyContainerPermissionAccessEntry(string keyStore, string providerName, int providerType, string keyContainerName, int keySpec, KeyContainerPermissionFlags flags)
		{
			this.m_providerName = ((providerName == null) ? "*" : providerName);
			this.m_providerType = providerType;
			this.m_keyContainerName = ((keyContainerName == null) ? "*" : keyContainerName);
			this.m_keySpec = keySpec;
			this.KeyStore = keyStore;
			this.Flags = flags;
		}

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06002694 RID: 9876 RVA: 0x0008BDB1 File Offset: 0x00089FB1
		// (set) Token: 0x06002695 RID: 9877 RVA: 0x0008BDBC File Offset: 0x00089FBC
		public string KeyStore
		{
			get
			{
				return this.m_keyStore;
			}
			set
			{
				if (KeyContainerPermissionAccessEntry.IsUnrestrictedEntry(value, this.ProviderName, this.ProviderType, this.KeyContainerName, this.KeySpec))
				{
					throw new ArgumentException(Environment.GetResourceString("Arg_InvalidAccessEntry"));
				}
				if (value == null)
				{
					this.m_keyStore = "*";
					return;
				}
				if (value != "User" && value != "Machine" && value != "*")
				{
					throw new ArgumentException(Environment.GetResourceString("Argument_InvalidKeyStore", new object[]
					{
						value
					}), "value");
				}
				this.m_keyStore = value;
			}
		}

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06002696 RID: 9878 RVA: 0x0008BE55 File Offset: 0x0008A055
		// (set) Token: 0x06002697 RID: 9879 RVA: 0x0008BE60 File Offset: 0x0008A060
		public string ProviderName
		{
			get
			{
				return this.m_providerName;
			}
			set
			{
				if (KeyContainerPermissionAccessEntry.IsUnrestrictedEntry(this.KeyStore, value, this.ProviderType, this.KeyContainerName, this.KeySpec))
				{
					throw new ArgumentException(Environment.GetResourceString("Arg_InvalidAccessEntry"));
				}
				if (value == null)
				{
					this.m_providerName = "*";
					return;
				}
				this.m_providerName = value;
			}
		}

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06002698 RID: 9880 RVA: 0x0008BEB3 File Offset: 0x0008A0B3
		// (set) Token: 0x06002699 RID: 9881 RVA: 0x0008BEBB File Offset: 0x0008A0BB
		public int ProviderType
		{
			get
			{
				return this.m_providerType;
			}
			set
			{
				if (KeyContainerPermissionAccessEntry.IsUnrestrictedEntry(this.KeyStore, this.ProviderName, value, this.KeyContainerName, this.KeySpec))
				{
					throw new ArgumentException(Environment.GetResourceString("Arg_InvalidAccessEntry"));
				}
				this.m_providerType = value;
			}
		}

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x0600269A RID: 9882 RVA: 0x0008BEF4 File Offset: 0x0008A0F4
		// (set) Token: 0x0600269B RID: 9883 RVA: 0x0008BEFC File Offset: 0x0008A0FC
		public string KeyContainerName
		{
			get
			{
				return this.m_keyContainerName;
			}
			set
			{
				if (KeyContainerPermissionAccessEntry.IsUnrestrictedEntry(this.KeyStore, this.ProviderName, this.ProviderType, value, this.KeySpec))
				{
					throw new ArgumentException(Environment.GetResourceString("Arg_InvalidAccessEntry"));
				}
				if (value == null)
				{
					this.m_keyContainerName = "*";
					return;
				}
				this.m_keyContainerName = value;
			}
		}

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x0600269C RID: 9884 RVA: 0x0008BF4F File Offset: 0x0008A14F
		// (set) Token: 0x0600269D RID: 9885 RVA: 0x0008BF57 File Offset: 0x0008A157
		public int KeySpec
		{
			get
			{
				return this.m_keySpec;
			}
			set
			{
				if (KeyContainerPermissionAccessEntry.IsUnrestrictedEntry(this.KeyStore, this.ProviderName, this.ProviderType, this.KeyContainerName, value))
				{
					throw new ArgumentException(Environment.GetResourceString("Arg_InvalidAccessEntry"));
				}
				this.m_keySpec = value;
			}
		}

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x0600269E RID: 9886 RVA: 0x0008BF90 File Offset: 0x0008A190
		// (set) Token: 0x0600269F RID: 9887 RVA: 0x0008BF98 File Offset: 0x0008A198
		public KeyContainerPermissionFlags Flags
		{
			get
			{
				return this.m_flags;
			}
			set
			{
				KeyContainerPermission.VerifyFlags(value);
				this.m_flags = value;
			}
		}

		// Token: 0x060026A0 RID: 9888 RVA: 0x0008BFA8 File Offset: 0x0008A1A8
		public override bool Equals(object o)
		{
			KeyContainerPermissionAccessEntry keyContainerPermissionAccessEntry = o as KeyContainerPermissionAccessEntry;
			return keyContainerPermissionAccessEntry != null && !(keyContainerPermissionAccessEntry.m_keyStore != this.m_keyStore) && !(keyContainerPermissionAccessEntry.m_providerName != this.m_providerName) && keyContainerPermissionAccessEntry.m_providerType == this.m_providerType && !(keyContainerPermissionAccessEntry.m_keyContainerName != this.m_keyContainerName) && keyContainerPermissionAccessEntry.m_keySpec == this.m_keySpec;
		}

		// Token: 0x060026A1 RID: 9889 RVA: 0x0008C024 File Offset: 0x0008A224
		public override int GetHashCode()
		{
			int num = 0;
			num |= (this.m_keyStore.GetHashCode() & 255) << 24;
			num |= (this.m_providerName.GetHashCode() & 255) << 16;
			num |= (this.m_providerType & 15) << 12;
			num |= (this.m_keyContainerName.GetHashCode() & 255) << 4;
			return num | (this.m_keySpec & 15);
		}

		// Token: 0x060026A2 RID: 9890 RVA: 0x0008C094 File Offset: 0x0008A294
		internal bool IsSubsetOf(KeyContainerPermissionAccessEntry target)
		{
			return (!(target.m_keyStore != "*") || !(this.m_keyStore != target.m_keyStore)) && (!(target.m_providerName != "*") || !(this.m_providerName != target.m_providerName)) && (target.m_providerType == -1 || this.m_providerType == target.m_providerType) && (!(target.m_keyContainerName != "*") || !(this.m_keyContainerName != target.m_keyContainerName)) && (target.m_keySpec == -1 || this.m_keySpec == target.m_keySpec);
		}

		// Token: 0x060026A3 RID: 9891 RVA: 0x0008C14C File Offset: 0x0008A34C
		internal static bool IsUnrestrictedEntry(string keyStore, string providerName, int providerType, string keyContainerName, int keySpec)
		{
			return (!(keyStore != "*") || keyStore == null) && (!(providerName != "*") || providerName == null) && providerType == -1 && (!(keyContainerName != "*") || keyContainerName == null) && keySpec == -1;
		}

		// Token: 0x04000EAE RID: 3758
		private string m_keyStore;

		// Token: 0x04000EAF RID: 3759
		private string m_providerName;

		// Token: 0x04000EB0 RID: 3760
		private int m_providerType;

		// Token: 0x04000EB1 RID: 3761
		private string m_keyContainerName;

		// Token: 0x04000EB2 RID: 3762
		private int m_keySpec;

		// Token: 0x04000EB3 RID: 3763
		private KeyContainerPermissionFlags m_flags;
	}
}
