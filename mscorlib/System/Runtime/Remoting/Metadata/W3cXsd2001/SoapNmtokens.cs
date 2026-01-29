using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007CB RID: 1995
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapNmtokens : ISoapXsd
	{
		// Token: 0x17000E80 RID: 3712
		// (get) Token: 0x060056DA RID: 22234 RVA: 0x00131E9D File Offset: 0x0013009D
		public static string XsdType
		{
			get
			{
				return "NMTOKENS";
			}
		}

		// Token: 0x060056DB RID: 22235 RVA: 0x00131EA4 File Offset: 0x001300A4
		public string GetXsdType()
		{
			return SoapNmtokens.XsdType;
		}

		// Token: 0x060056DC RID: 22236 RVA: 0x00131EAB File Offset: 0x001300AB
		public SoapNmtokens()
		{
		}

		// Token: 0x060056DD RID: 22237 RVA: 0x00131EB3 File Offset: 0x001300B3
		public SoapNmtokens(string value)
		{
			this._value = value;
		}

		// Token: 0x17000E81 RID: 3713
		// (get) Token: 0x060056DE RID: 22238 RVA: 0x00131EC2 File Offset: 0x001300C2
		// (set) Token: 0x060056DF RID: 22239 RVA: 0x00131ECA File Offset: 0x001300CA
		public string Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = value;
			}
		}

		// Token: 0x060056E0 RID: 22240 RVA: 0x00131ED3 File Offset: 0x001300D3
		public override string ToString()
		{
			return SoapType.Escape(this._value);
		}

		// Token: 0x060056E1 RID: 22241 RVA: 0x00131EE0 File Offset: 0x001300E0
		public static SoapNmtokens Parse(string value)
		{
			return new SoapNmtokens(value);
		}

		// Token: 0x04002770 RID: 10096
		private string _value;
	}
}
