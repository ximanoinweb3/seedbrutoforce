using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;

namespace System.Security.Policy
{
	// Token: 0x0200034A RID: 842
	[ComVisible(true)]
	[Serializable]
	public sealed class Publisher : EvidenceBase, IIdentityPermissionFactory
	{
		// Token: 0x06002AD8 RID: 10968 RVA: 0x0009F460 File Offset: 0x0009D660
		public Publisher(X509Certificate cert)
		{
			if (cert == null)
			{
				throw new ArgumentNullException("cert");
			}
			this.m_cert = cert;
		}

		// Token: 0x06002AD9 RID: 10969 RVA: 0x0009F47D File Offset: 0x0009D67D
		public IPermission CreateIdentityPermission(Evidence evidence)
		{
			return new PublisherIdentityPermission(this.m_cert);
		}

		// Token: 0x06002ADA RID: 10970 RVA: 0x0009F48C File Offset: 0x0009D68C
		public override bool Equals(object o)
		{
			Publisher publisher = o as Publisher;
			return publisher != null && Publisher.PublicKeyEquals(this.m_cert, publisher.m_cert);
		}

		// Token: 0x06002ADB RID: 10971 RVA: 0x0009F4B8 File Offset: 0x0009D6B8
		internal static bool PublicKeyEquals(X509Certificate cert1, X509Certificate cert2)
		{
			if (cert1 == null)
			{
				return cert2 == null;
			}
			if (cert2 == null)
			{
				return false;
			}
			byte[] publicKey = cert1.GetPublicKey();
			string keyAlgorithm = cert1.GetKeyAlgorithm();
			byte[] keyAlgorithmParameters = cert1.GetKeyAlgorithmParameters();
			byte[] publicKey2 = cert2.GetPublicKey();
			string keyAlgorithm2 = cert2.GetKeyAlgorithm();
			byte[] keyAlgorithmParameters2 = cert2.GetKeyAlgorithmParameters();
			int num = publicKey.Length;
			if (num != publicKey2.Length)
			{
				return false;
			}
			for (int i = 0; i < num; i++)
			{
				if (publicKey[i] != publicKey2[i])
				{
					return false;
				}
			}
			if (!keyAlgorithm.Equals(keyAlgorithm2))
			{
				return false;
			}
			num = keyAlgorithmParameters.Length;
			if (keyAlgorithmParameters2.Length != num)
			{
				return false;
			}
			for (int j = 0; j < num; j++)
			{
				if (keyAlgorithmParameters[j] != keyAlgorithmParameters2[j])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002ADC RID: 10972 RVA: 0x0009F563 File Offset: 0x0009D763
		public override int GetHashCode()
		{
			return this.m_cert.GetHashCode();
		}

		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x06002ADD RID: 10973 RVA: 0x0009F570 File Offset: 0x0009D770
		public X509Certificate Certificate
		{
			get
			{
				return new X509Certificate(this.m_cert);
			}
		}

		// Token: 0x06002ADE RID: 10974 RVA: 0x0009F57D File Offset: 0x0009D77D
		public override EvidenceBase Clone()
		{
			return new Publisher(this.m_cert);
		}

		// Token: 0x06002ADF RID: 10975 RVA: 0x0009F58A File Offset: 0x0009D78A
		public object Copy()
		{
			return this.Clone();
		}

		// Token: 0x06002AE0 RID: 10976 RVA: 0x0009F594 File Offset: 0x0009D794
		internal SecurityElement ToXml()
		{
			SecurityElement securityElement = new SecurityElement("System.Security.Policy.Publisher");
			securityElement.AddAttribute("version", "1");
			securityElement.AddChild(new SecurityElement("X509v3Certificate", (this.m_cert != null) ? this.m_cert.GetRawCertDataString() : ""));
			return securityElement;
		}

		// Token: 0x06002AE1 RID: 10977 RVA: 0x0009F5E7 File Offset: 0x0009D7E7
		public override string ToString()
		{
			return this.ToXml().ToString();
		}

		// Token: 0x06002AE2 RID: 10978 RVA: 0x0009F5F4 File Offset: 0x0009D7F4
		internal object Normalize()
		{
			return new MemoryStream(this.m_cert.GetRawCertData())
			{
				Position = 0L
			};
		}

		// Token: 0x040010FE RID: 4350
		private X509Certificate m_cert;
	}
}
