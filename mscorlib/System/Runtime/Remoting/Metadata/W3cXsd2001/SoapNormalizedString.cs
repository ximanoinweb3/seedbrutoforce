using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007C4 RID: 1988
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapNormalizedString : ISoapXsd
	{
		// Token: 0x17000E72 RID: 3698
		// (get) Token: 0x060056A0 RID: 22176 RVA: 0x00131B3F File Offset: 0x0012FD3F
		public static string XsdType
		{
			get
			{
				return "normalizedString";
			}
		}

		// Token: 0x060056A1 RID: 22177 RVA: 0x00131B46 File Offset: 0x0012FD46
		public string GetXsdType()
		{
			return SoapNormalizedString.XsdType;
		}

		// Token: 0x060056A2 RID: 22178 RVA: 0x00131B4D File Offset: 0x0012FD4D
		public SoapNormalizedString()
		{
		}

		// Token: 0x060056A3 RID: 22179 RVA: 0x00131B55 File Offset: 0x0012FD55
		public SoapNormalizedString(string value)
		{
			this._value = this.Validate(value);
		}

		// Token: 0x17000E73 RID: 3699
		// (get) Token: 0x060056A4 RID: 22180 RVA: 0x00131B6A File Offset: 0x0012FD6A
		// (set) Token: 0x060056A5 RID: 22181 RVA: 0x00131B72 File Offset: 0x0012FD72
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

		// Token: 0x060056A6 RID: 22182 RVA: 0x00131B81 File Offset: 0x0012FD81
		public override string ToString()
		{
			return SoapType.Escape(this._value);
		}

		// Token: 0x060056A7 RID: 22183 RVA: 0x00131B8E File Offset: 0x0012FD8E
		public static SoapNormalizedString Parse(string value)
		{
			return new SoapNormalizedString(value);
		}

		// Token: 0x060056A8 RID: 22184 RVA: 0x00131B98 File Offset: 0x0012FD98
		private string Validate(string value)
		{
			if (value == null || value.Length == 0)
			{
				return value;
			}
			char[] anyOf = new char[]
			{
				'\r',
				'\n',
				'\t'
			};
			int num = value.LastIndexOfAny(anyOf);
			if (num > -1)
			{
				throw new RemotingException(Environment.GetResourceString("Remoting_SOAPInteropxsdInvalid", new object[]
				{
					"xsd:normalizedString",
					value
				}));
			}
			return value;
		}

		// Token: 0x04002769 RID: 10089
		private string _value;
	}
}
