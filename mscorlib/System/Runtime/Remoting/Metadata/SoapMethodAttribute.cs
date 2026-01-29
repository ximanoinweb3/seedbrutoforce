using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Remoting.Metadata
{
	// Token: 0x020007AB RID: 1963
	[AttributeUsage(AttributeTargets.Method)]
	[ComVisible(true)]
	public sealed class SoapMethodAttribute : SoapAttribute
	{
		// Token: 0x17000E3C RID: 3644
		// (get) Token: 0x060055D3 RID: 21971 RVA: 0x00130057 File Offset: 0x0012E257
		internal bool SoapActionExplicitySet
		{
			get
			{
				return this._bSoapActionExplicitySet;
			}
		}

		// Token: 0x17000E3D RID: 3645
		// (get) Token: 0x060055D4 RID: 21972 RVA: 0x0013005F File Offset: 0x0012E25F
		// (set) Token: 0x060055D5 RID: 21973 RVA: 0x00130095 File Offset: 0x0012E295
		public string SoapAction
		{
			[SecuritySafeCritical]
			get
			{
				if (this._SoapAction == null)
				{
					this._SoapAction = this.XmlTypeNamespaceOfDeclaringType + "#" + ((MemberInfo)this.ReflectInfo).Name;
				}
				return this._SoapAction;
			}
			set
			{
				this._SoapAction = value;
				this._bSoapActionExplicitySet = true;
			}
		}

		// Token: 0x17000E3E RID: 3646
		// (get) Token: 0x060055D6 RID: 21974 RVA: 0x001300A5 File Offset: 0x0012E2A5
		// (set) Token: 0x060055D7 RID: 21975 RVA: 0x001300A8 File Offset: 0x0012E2A8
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

		// Token: 0x17000E3F RID: 3647
		// (get) Token: 0x060055D8 RID: 21976 RVA: 0x001300B9 File Offset: 0x0012E2B9
		// (set) Token: 0x060055D9 RID: 21977 RVA: 0x001300D5 File Offset: 0x0012E2D5
		public override string XmlNamespace
		{
			[SecuritySafeCritical]
			get
			{
				if (this.ProtXmlNamespace == null)
				{
					this.ProtXmlNamespace = this.XmlTypeNamespaceOfDeclaringType;
				}
				return this.ProtXmlNamespace;
			}
			set
			{
				this.ProtXmlNamespace = value;
			}
		}

		// Token: 0x17000E40 RID: 3648
		// (get) Token: 0x060055DA RID: 21978 RVA: 0x001300DE File Offset: 0x0012E2DE
		// (set) Token: 0x060055DB RID: 21979 RVA: 0x00130116 File Offset: 0x0012E316
		public string ResponseXmlElementName
		{
			get
			{
				if (this._responseXmlElementName == null && this.ReflectInfo != null)
				{
					this._responseXmlElementName = ((MemberInfo)this.ReflectInfo).Name + "Response";
				}
				return this._responseXmlElementName;
			}
			set
			{
				this._responseXmlElementName = value;
			}
		}

		// Token: 0x17000E41 RID: 3649
		// (get) Token: 0x060055DC RID: 21980 RVA: 0x0013011F File Offset: 0x0012E31F
		// (set) Token: 0x060055DD RID: 21981 RVA: 0x0013013B File Offset: 0x0012E33B
		public string ResponseXmlNamespace
		{
			get
			{
				if (this._responseXmlNamespace == null)
				{
					this._responseXmlNamespace = this.XmlNamespace;
				}
				return this._responseXmlNamespace;
			}
			set
			{
				this._responseXmlNamespace = value;
			}
		}

		// Token: 0x17000E42 RID: 3650
		// (get) Token: 0x060055DE RID: 21982 RVA: 0x00130144 File Offset: 0x0012E344
		// (set) Token: 0x060055DF RID: 21983 RVA: 0x0013015F File Offset: 0x0012E35F
		public string ReturnXmlElementName
		{
			get
			{
				if (this._returnXmlElementName == null)
				{
					this._returnXmlElementName = "return";
				}
				return this._returnXmlElementName;
			}
			set
			{
				this._returnXmlElementName = value;
			}
		}

		// Token: 0x17000E43 RID: 3651
		// (get) Token: 0x060055E0 RID: 21984 RVA: 0x00130168 File Offset: 0x0012E368
		private string XmlTypeNamespaceOfDeclaringType
		{
			[SecurityCritical]
			get
			{
				if (this.ReflectInfo != null)
				{
					Type declaringType = ((MemberInfo)this.ReflectInfo).DeclaringType;
					return XmlNamespaceEncoder.GetXmlNamespaceForType((RuntimeType)declaringType, null);
				}
				return null;
			}
		}

		// Token: 0x04002720 RID: 10016
		private string _SoapAction;

		// Token: 0x04002721 RID: 10017
		private string _responseXmlElementName;

		// Token: 0x04002722 RID: 10018
		private string _responseXmlNamespace;

		// Token: 0x04002723 RID: 10019
		private string _returnXmlElementName;

		// Token: 0x04002724 RID: 10020
		private bool _bSoapActionExplicitySet;
	}
}
