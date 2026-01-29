using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Remoting.Metadata
{
	// Token: 0x020007AA RID: 1962
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface)]
	[ComVisible(true)]
	public sealed class SoapTypeAttribute : SoapAttribute
	{
		// Token: 0x060055C1 RID: 21953 RVA: 0x0012FEAA File Offset: 0x0012E0AA
		internal bool IsInteropXmlElement()
		{
			return (this._explicitlySet & (SoapTypeAttribute.ExplicitlySet.XmlElementName | SoapTypeAttribute.ExplicitlySet.XmlNamespace)) > SoapTypeAttribute.ExplicitlySet.None;
		}

		// Token: 0x060055C2 RID: 21954 RVA: 0x0012FEB7 File Offset: 0x0012E0B7
		internal bool IsInteropXmlType()
		{
			return (this._explicitlySet & (SoapTypeAttribute.ExplicitlySet.XmlTypeName | SoapTypeAttribute.ExplicitlySet.XmlTypeNamespace)) > SoapTypeAttribute.ExplicitlySet.None;
		}

		// Token: 0x17000E35 RID: 3637
		// (get) Token: 0x060055C3 RID: 21955 RVA: 0x0012FEC5 File Offset: 0x0012E0C5
		// (set) Token: 0x060055C4 RID: 21956 RVA: 0x0012FECD File Offset: 0x0012E0CD
		public SoapOption SoapOptions
		{
			get
			{
				return this._SoapOptions;
			}
			set
			{
				this._SoapOptions = value;
			}
		}

		// Token: 0x17000E36 RID: 3638
		// (get) Token: 0x060055C5 RID: 21957 RVA: 0x0012FED6 File Offset: 0x0012E0D6
		// (set) Token: 0x060055C6 RID: 21958 RVA: 0x0012FF04 File Offset: 0x0012E104
		public string XmlElementName
		{
			get
			{
				if (this._XmlElementName == null && this.ReflectInfo != null)
				{
					this._XmlElementName = SoapTypeAttribute.GetTypeName((Type)this.ReflectInfo);
				}
				return this._XmlElementName;
			}
			set
			{
				this._XmlElementName = value;
				this._explicitlySet |= SoapTypeAttribute.ExplicitlySet.XmlElementName;
			}
		}

		// Token: 0x17000E37 RID: 3639
		// (get) Token: 0x060055C7 RID: 21959 RVA: 0x0012FF1B File Offset: 0x0012E11B
		// (set) Token: 0x060055C8 RID: 21960 RVA: 0x0012FF3F File Offset: 0x0012E13F
		public override string XmlNamespace
		{
			get
			{
				if (this.ProtXmlNamespace == null && this.ReflectInfo != null)
				{
					this.ProtXmlNamespace = this.XmlTypeNamespace;
				}
				return this.ProtXmlNamespace;
			}
			set
			{
				this.ProtXmlNamespace = value;
				this._explicitlySet |= SoapTypeAttribute.ExplicitlySet.XmlNamespace;
			}
		}

		// Token: 0x17000E38 RID: 3640
		// (get) Token: 0x060055C9 RID: 21961 RVA: 0x0012FF56 File Offset: 0x0012E156
		// (set) Token: 0x060055CA RID: 21962 RVA: 0x0012FF84 File Offset: 0x0012E184
		public string XmlTypeName
		{
			get
			{
				if (this._XmlTypeName == null && this.ReflectInfo != null)
				{
					this._XmlTypeName = SoapTypeAttribute.GetTypeName((Type)this.ReflectInfo);
				}
				return this._XmlTypeName;
			}
			set
			{
				this._XmlTypeName = value;
				this._explicitlySet |= SoapTypeAttribute.ExplicitlySet.XmlTypeName;
			}
		}

		// Token: 0x17000E39 RID: 3641
		// (get) Token: 0x060055CB RID: 21963 RVA: 0x0012FF9B File Offset: 0x0012E19B
		// (set) Token: 0x060055CC RID: 21964 RVA: 0x0012FFCA File Offset: 0x0012E1CA
		public string XmlTypeNamespace
		{
			[SecuritySafeCritical]
			get
			{
				if (this._XmlTypeNamespace == null && this.ReflectInfo != null)
				{
					this._XmlTypeNamespace = XmlNamespaceEncoder.GetXmlNamespaceForTypeNamespace((RuntimeType)this.ReflectInfo, null);
				}
				return this._XmlTypeNamespace;
			}
			set
			{
				this._XmlTypeNamespace = value;
				this._explicitlySet |= SoapTypeAttribute.ExplicitlySet.XmlTypeNamespace;
			}
		}

		// Token: 0x17000E3A RID: 3642
		// (get) Token: 0x060055CD RID: 21965 RVA: 0x0012FFE1 File Offset: 0x0012E1E1
		// (set) Token: 0x060055CE RID: 21966 RVA: 0x0012FFE9 File Offset: 0x0012E1E9
		public XmlFieldOrderOption XmlFieldOrder
		{
			get
			{
				return this._XmlFieldOrder;
			}
			set
			{
				this._XmlFieldOrder = value;
			}
		}

		// Token: 0x17000E3B RID: 3643
		// (get) Token: 0x060055CF RID: 21967 RVA: 0x0012FFF2 File Offset: 0x0012E1F2
		// (set) Token: 0x060055D0 RID: 21968 RVA: 0x0012FFF5 File Offset: 0x0012E1F5
		public override bool UseAttribute
		{
			get
			{
				return false;
			}
			set
			{
				throw new RemotingException(Environment.GetResourceString("Remoting_Attribute_UseAttributeNotsettable"));
			}
		}

		// Token: 0x060055D1 RID: 21969 RVA: 0x00130008 File Offset: 0x0012E208
		private static string GetTypeName(Type t)
		{
			if (!t.IsNested)
			{
				return t.Name;
			}
			string fullName = t.FullName;
			string @namespace = t.Namespace;
			if (@namespace == null || @namespace.Length == 0)
			{
				return fullName;
			}
			return fullName.Substring(@namespace.Length + 1);
		}

		// Token: 0x0400271A RID: 10010
		private SoapTypeAttribute.ExplicitlySet _explicitlySet;

		// Token: 0x0400271B RID: 10011
		private SoapOption _SoapOptions;

		// Token: 0x0400271C RID: 10012
		private string _XmlElementName;

		// Token: 0x0400271D RID: 10013
		private string _XmlTypeName;

		// Token: 0x0400271E RID: 10014
		private string _XmlTypeNamespace;

		// Token: 0x0400271F RID: 10015
		private XmlFieldOrderOption _XmlFieldOrder;

		// Token: 0x02000C38 RID: 3128
		[Flags]
		[Serializable]
		private enum ExplicitlySet
		{
			// Token: 0x040036F9 RID: 14073
			None = 0,
			// Token: 0x040036FA RID: 14074
			XmlElementName = 1,
			// Token: 0x040036FB RID: 14075
			XmlNamespace = 2,
			// Token: 0x040036FC RID: 14076
			XmlTypeName = 4,
			// Token: 0x040036FD RID: 14077
			XmlTypeNamespace = 8
		}
	}
}
