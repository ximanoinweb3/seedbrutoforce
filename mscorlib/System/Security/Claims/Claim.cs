using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;

namespace System.Security.Claims
{
	// Token: 0x020002EF RID: 751
	[Serializable]
	public class Claim
	{
		// Token: 0x060026ED RID: 9965 RVA: 0x0008DD1F File Offset: 0x0008BF1F
		public Claim(BinaryReader reader) : this(reader, null)
		{
		}

		// Token: 0x060026EE RID: 9966 RVA: 0x0008DD29 File Offset: 0x0008BF29
		public Claim(BinaryReader reader, ClaimsIdentity subject)
		{
			this.m_propertyLock = new object();
			base..ctor();
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			this.Initialize(reader, subject);
		}

		// Token: 0x060026EF RID: 9967 RVA: 0x0008DD52 File Offset: 0x0008BF52
		public Claim(string type, string value) : this(type, value, "http://www.w3.org/2001/XMLSchema#string", "LOCAL AUTHORITY", "LOCAL AUTHORITY", null)
		{
		}

		// Token: 0x060026F0 RID: 9968 RVA: 0x0008DD6C File Offset: 0x0008BF6C
		public Claim(string type, string value, string valueType) : this(type, value, valueType, "LOCAL AUTHORITY", "LOCAL AUTHORITY", null)
		{
		}

		// Token: 0x060026F1 RID: 9969 RVA: 0x0008DD82 File Offset: 0x0008BF82
		public Claim(string type, string value, string valueType, string issuer) : this(type, value, valueType, issuer, issuer, null)
		{
		}

		// Token: 0x060026F2 RID: 9970 RVA: 0x0008DD92 File Offset: 0x0008BF92
		public Claim(string type, string value, string valueType, string issuer, string originalIssuer) : this(type, value, valueType, issuer, originalIssuer, null)
		{
		}

		// Token: 0x060026F3 RID: 9971 RVA: 0x0008DDA4 File Offset: 0x0008BFA4
		public Claim(string type, string value, string valueType, string issuer, string originalIssuer, ClaimsIdentity subject) : this(type, value, valueType, issuer, originalIssuer, subject, null, null)
		{
		}

		// Token: 0x060026F4 RID: 9972 RVA: 0x0008DDC4 File Offset: 0x0008BFC4
		internal Claim(string type, string value, string valueType, string issuer, string originalIssuer, ClaimsIdentity subject, string propertyKey, string propertyValue)
		{
			this.m_propertyLock = new object();
			base..ctor();
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.m_type = type;
			this.m_value = value;
			if (string.IsNullOrEmpty(valueType))
			{
				this.m_valueType = "http://www.w3.org/2001/XMLSchema#string";
			}
			else
			{
				this.m_valueType = valueType;
			}
			if (string.IsNullOrEmpty(issuer))
			{
				this.m_issuer = "LOCAL AUTHORITY";
			}
			else
			{
				this.m_issuer = issuer;
			}
			if (string.IsNullOrEmpty(originalIssuer))
			{
				this.m_originalIssuer = this.m_issuer;
			}
			else
			{
				this.m_originalIssuer = originalIssuer;
			}
			this.m_subject = subject;
			if (propertyKey != null)
			{
				this.Properties.Add(propertyKey, propertyValue);
			}
		}

		// Token: 0x060026F5 RID: 9973 RVA: 0x0008DE80 File Offset: 0x0008C080
		protected Claim(Claim other) : this(other, (other == null) ? null : other.m_subject)
		{
		}

		// Token: 0x060026F6 RID: 9974 RVA: 0x0008DE98 File Offset: 0x0008C098
		protected Claim(Claim other, ClaimsIdentity subject)
		{
			this.m_propertyLock = new object();
			base..ctor();
			if (other == null)
			{
				throw new ArgumentNullException("other");
			}
			this.m_issuer = other.m_issuer;
			this.m_originalIssuer = other.m_originalIssuer;
			this.m_subject = subject;
			this.m_type = other.m_type;
			this.m_value = other.m_value;
			this.m_valueType = other.m_valueType;
			if (other.m_properties != null)
			{
				this.m_properties = new Dictionary<string, string>();
				foreach (string key in other.m_properties.Keys)
				{
					this.m_properties.Add(key, other.m_properties[key]);
				}
			}
			if (other.m_userSerializationData != null)
			{
				this.m_userSerializationData = (other.m_userSerializationData.Clone() as byte[]);
			}
		}

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x060026F7 RID: 9975 RVA: 0x0008DF94 File Offset: 0x0008C194
		protected virtual byte[] CustomSerializationData
		{
			get
			{
				return this.m_userSerializationData;
			}
		}

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x060026F8 RID: 9976 RVA: 0x0008DF9C File Offset: 0x0008C19C
		public string Issuer
		{
			get
			{
				return this.m_issuer;
			}
		}

		// Token: 0x060026F9 RID: 9977 RVA: 0x0008DFA4 File Offset: 0x0008C1A4
		[OnDeserialized]
		private void OnDeserializedMethod(StreamingContext context)
		{
			this.m_propertyLock = new object();
		}

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x060026FA RID: 9978 RVA: 0x0008DFB1 File Offset: 0x0008C1B1
		public string OriginalIssuer
		{
			get
			{
				return this.m_originalIssuer;
			}
		}

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x060026FB RID: 9979 RVA: 0x0008DFBC File Offset: 0x0008C1BC
		public IDictionary<string, string> Properties
		{
			get
			{
				if (this.m_properties == null)
				{
					object propertyLock = this.m_propertyLock;
					lock (propertyLock)
					{
						if (this.m_properties == null)
						{
							this.m_properties = new Dictionary<string, string>();
						}
					}
				}
				return this.m_properties;
			}
		}

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x060026FC RID: 9980 RVA: 0x0008E018 File Offset: 0x0008C218
		// (set) Token: 0x060026FD RID: 9981 RVA: 0x0008E020 File Offset: 0x0008C220
		public ClaimsIdentity Subject
		{
			get
			{
				return this.m_subject;
			}
			internal set
			{
				this.m_subject = value;
			}
		}

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x060026FE RID: 9982 RVA: 0x0008E029 File Offset: 0x0008C229
		public string Type
		{
			get
			{
				return this.m_type;
			}
		}

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x060026FF RID: 9983 RVA: 0x0008E031 File Offset: 0x0008C231
		public string Value
		{
			get
			{
				return this.m_value;
			}
		}

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x06002700 RID: 9984 RVA: 0x0008E039 File Offset: 0x0008C239
		public string ValueType
		{
			get
			{
				return this.m_valueType;
			}
		}

		// Token: 0x06002701 RID: 9985 RVA: 0x0008E041 File Offset: 0x0008C241
		public virtual Claim Clone()
		{
			return this.Clone(null);
		}

		// Token: 0x06002702 RID: 9986 RVA: 0x0008E04A File Offset: 0x0008C24A
		public virtual Claim Clone(ClaimsIdentity identity)
		{
			return new Claim(this, identity);
		}

		// Token: 0x06002703 RID: 9987 RVA: 0x0008E054 File Offset: 0x0008C254
		private void Initialize(BinaryReader reader, ClaimsIdentity subject)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			this.m_subject = subject;
			Claim.SerializationMask serializationMask = (Claim.SerializationMask)reader.ReadInt32();
			int num = 1;
			int num2 = reader.ReadInt32();
			this.m_value = reader.ReadString();
			if ((serializationMask & Claim.SerializationMask.NameClaimType) == Claim.SerializationMask.NameClaimType)
			{
				this.m_type = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name";
			}
			else if ((serializationMask & Claim.SerializationMask.RoleClaimType) == Claim.SerializationMask.RoleClaimType)
			{
				this.m_type = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role";
			}
			else
			{
				this.m_type = reader.ReadString();
				num++;
			}
			if ((serializationMask & Claim.SerializationMask.StringType) == Claim.SerializationMask.StringType)
			{
				this.m_valueType = reader.ReadString();
				num++;
			}
			else
			{
				this.m_valueType = "http://www.w3.org/2001/XMLSchema#string";
			}
			if ((serializationMask & Claim.SerializationMask.Issuer) == Claim.SerializationMask.Issuer)
			{
				this.m_issuer = reader.ReadString();
				num++;
			}
			else
			{
				this.m_issuer = "LOCAL AUTHORITY";
			}
			if ((serializationMask & Claim.SerializationMask.OriginalIssuerEqualsIssuer) == Claim.SerializationMask.OriginalIssuerEqualsIssuer)
			{
				this.m_originalIssuer = this.m_issuer;
			}
			else if ((serializationMask & Claim.SerializationMask.OriginalIssuer) == Claim.SerializationMask.OriginalIssuer)
			{
				this.m_originalIssuer = reader.ReadString();
				num++;
			}
			else
			{
				this.m_originalIssuer = "LOCAL AUTHORITY";
			}
			if ((serializationMask & Claim.SerializationMask.HasProperties) == Claim.SerializationMask.HasProperties)
			{
				int num3 = reader.ReadInt32();
				for (int i = 0; i < num3; i++)
				{
					this.Properties.Add(reader.ReadString(), reader.ReadString());
				}
			}
			if ((serializationMask & Claim.SerializationMask.UserData) == Claim.SerializationMask.UserData)
			{
				int count = reader.ReadInt32();
				this.m_userSerializationData = reader.ReadBytes(count);
				num++;
			}
			for (int j = num; j < num2; j++)
			{
				reader.ReadString();
			}
		}

		// Token: 0x06002704 RID: 9988 RVA: 0x0008E1BE File Offset: 0x0008C3BE
		public virtual void WriteTo(BinaryWriter writer)
		{
			this.WriteTo(writer, null);
		}

		// Token: 0x06002705 RID: 9989 RVA: 0x0008E1C8 File Offset: 0x0008C3C8
		protected virtual void WriteTo(BinaryWriter writer, byte[] userData)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			int num = 1;
			Claim.SerializationMask serializationMask = Claim.SerializationMask.None;
			if (string.Equals(this.m_type, "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name"))
			{
				serializationMask |= Claim.SerializationMask.NameClaimType;
			}
			else if (string.Equals(this.m_type, "http://schemas.microsoft.com/ws/2008/06/identity/claims/role"))
			{
				serializationMask |= Claim.SerializationMask.RoleClaimType;
			}
			else
			{
				num++;
			}
			if (!string.Equals(this.m_valueType, "http://www.w3.org/2001/XMLSchema#string", StringComparison.Ordinal))
			{
				num++;
				serializationMask |= Claim.SerializationMask.StringType;
			}
			if (!string.Equals(this.m_issuer, "LOCAL AUTHORITY", StringComparison.Ordinal))
			{
				num++;
				serializationMask |= Claim.SerializationMask.Issuer;
			}
			if (string.Equals(this.m_originalIssuer, this.m_issuer, StringComparison.Ordinal))
			{
				serializationMask |= Claim.SerializationMask.OriginalIssuerEqualsIssuer;
			}
			else if (!string.Equals(this.m_originalIssuer, "LOCAL AUTHORITY", StringComparison.Ordinal))
			{
				num++;
				serializationMask |= Claim.SerializationMask.OriginalIssuer;
			}
			if (this.Properties.Count > 0)
			{
				num++;
				serializationMask |= Claim.SerializationMask.HasProperties;
			}
			if (userData != null && userData.Length != 0)
			{
				num++;
				serializationMask |= Claim.SerializationMask.UserData;
			}
			writer.Write((int)serializationMask);
			writer.Write(num);
			writer.Write(this.m_value);
			if ((serializationMask & Claim.SerializationMask.NameClaimType) != Claim.SerializationMask.NameClaimType && (serializationMask & Claim.SerializationMask.RoleClaimType) != Claim.SerializationMask.RoleClaimType)
			{
				writer.Write(this.m_type);
			}
			if ((serializationMask & Claim.SerializationMask.StringType) == Claim.SerializationMask.StringType)
			{
				writer.Write(this.m_valueType);
			}
			if ((serializationMask & Claim.SerializationMask.Issuer) == Claim.SerializationMask.Issuer)
			{
				writer.Write(this.m_issuer);
			}
			if ((serializationMask & Claim.SerializationMask.OriginalIssuer) == Claim.SerializationMask.OriginalIssuer)
			{
				writer.Write(this.m_originalIssuer);
			}
			if ((serializationMask & Claim.SerializationMask.HasProperties) == Claim.SerializationMask.HasProperties)
			{
				writer.Write(this.Properties.Count);
				foreach (string text in this.Properties.Keys)
				{
					writer.Write(text);
					writer.Write(this.Properties[text]);
				}
			}
			if ((serializationMask & Claim.SerializationMask.UserData) == Claim.SerializationMask.UserData)
			{
				writer.Write(userData.Length);
				writer.Write(userData);
			}
			writer.Flush();
		}

		// Token: 0x06002706 RID: 9990 RVA: 0x0008E3B0 File Offset: 0x0008C5B0
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}: {1}", this.m_type, this.m_value);
		}

		// Token: 0x04000EC8 RID: 3784
		private string m_issuer;

		// Token: 0x04000EC9 RID: 3785
		private string m_originalIssuer;

		// Token: 0x04000ECA RID: 3786
		private string m_type;

		// Token: 0x04000ECB RID: 3787
		private string m_value;

		// Token: 0x04000ECC RID: 3788
		private string m_valueType;

		// Token: 0x04000ECD RID: 3789
		[NonSerialized]
		private byte[] m_userSerializationData;

		// Token: 0x04000ECE RID: 3790
		private Dictionary<string, string> m_properties;

		// Token: 0x04000ECF RID: 3791
		[NonSerialized]
		private object m_propertyLock;

		// Token: 0x04000ED0 RID: 3792
		[NonSerialized]
		private ClaimsIdentity m_subject;

		// Token: 0x02000B19 RID: 2841
		private enum SerializationMask
		{
			// Token: 0x040032EB RID: 13035
			None,
			// Token: 0x040032EC RID: 13036
			NameClaimType,
			// Token: 0x040032ED RID: 13037
			RoleClaimType,
			// Token: 0x040032EE RID: 13038
			StringType = 4,
			// Token: 0x040032EF RID: 13039
			Issuer = 8,
			// Token: 0x040032F0 RID: 13040
			OriginalIssuerEqualsIssuer = 16,
			// Token: 0x040032F1 RID: 13041
			OriginalIssuer = 32,
			// Token: 0x040032F2 RID: 13042
			HasProperties = 64,
			// Token: 0x040032F3 RID: 13043
			UserData = 128
		}
	}
}
