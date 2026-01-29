using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007C5 RID: 1989
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapToken : ISoapXsd
	{
		// Token: 0x17000E74 RID: 3700
		// (get) Token: 0x060056A9 RID: 22185 RVA: 0x00131BF3 File Offset: 0x0012FDF3
		public static string XsdType
		{
			get
			{
				return "token";
			}
		}

		// Token: 0x060056AA RID: 22186 RVA: 0x00131BFA File Offset: 0x0012FDFA
		public string GetXsdType()
		{
			return SoapToken.XsdType;
		}

		// Token: 0x060056AB RID: 22187 RVA: 0x00131C01 File Offset: 0x0012FE01
		public SoapToken()
		{
		}

		// Token: 0x060056AC RID: 22188 RVA: 0x00131C09 File Offset: 0x0012FE09
		public SoapToken(string value)
		{
			this._value = this.Validate(value);
		}

		// Token: 0x17000E75 RID: 3701
		// (get) Token: 0x060056AD RID: 22189 RVA: 0x00131C1E File Offset: 0x0012FE1E
		// (set) Token: 0x060056AE RID: 22190 RVA: 0x00131C26 File Offset: 0x0012FE26
		public string Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = this.Validate(value);
			}
		}

		// Token: 0x060056AF RID: 22191 RVA: 0x00131C35 File Offset: 0x0012FE35
		public override string ToString()
		{
			return SoapType.Escape(this._value);
		}

		// Token: 0x060056B0 RID: 22192 RVA: 0x00131C42 File Offset: 0x0012FE42
		public static SoapToken Parse(string value)
		{
			return new SoapToken(value);
		}

		// Token: 0x060056B1 RID: 22193 RVA: 0x00131C4C File Offset: 0x0012FE4C
		private string Validate(string value)
		{
			if (value == null || value.Length == 0)
			{
				return value;
			}
			char[] anyOf = new char[]
			{
				'\r',
				'\t'
			};
			int num = value.LastIndexOfAny(anyOf);
			if (num > -1)
			{
				throw new RemotingException(Environment.GetResourceString("Remoting_SOAPInteropxsdInvalid", new object[]
				{
					"xsd:token",
					value
				}));
			}
			if (value.Length > 0 && (char.IsWhiteSpace(value[0]) || char.IsWhiteSpace(value[value.Length - 1])))
			{
				throw new RemotingException(Environment.GetResourceString("Remoting_SOAPInteropxsdInvalid", new object[]
				{
					"xsd:token",
					value
				}));
			}
			num = value.IndexOf("  ");
			if (num > -1)
			{
				throw new RemotingException(Environment.GetResourceString("Remoting_SOAPInteropxsdInvalid", new object[]
				{
					"xsd:token",
					value
				}));
			}
			return value;
		}

		// Token: 0x0400276A RID: 10090
		private string _value;
	}
}
