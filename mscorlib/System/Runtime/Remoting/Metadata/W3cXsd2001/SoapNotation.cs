using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007C3 RID: 1987
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapNotation : ISoapXsd
	{
		// Token: 0x17000E70 RID: 3696
		// (get) Token: 0x06005698 RID: 22168 RVA: 0x00131AF9 File Offset: 0x0012FCF9
		public static string XsdType
		{
			get
			{
				return "NOTATION";
			}
		}

		// Token: 0x06005699 RID: 22169 RVA: 0x00131B00 File Offset: 0x0012FD00
		public string GetXsdType()
		{
			return SoapNotation.XsdType;
		}

		// Token: 0x0600569A RID: 22170 RVA: 0x00131B07 File Offset: 0x0012FD07
		public SoapNotation()
		{
		}

		// Token: 0x0600569B RID: 22171 RVA: 0x00131B0F File Offset: 0x0012FD0F
		public SoapNotation(string value)
		{
			this._value = value;
		}

		// Token: 0x17000E71 RID: 3697
		// (get) Token: 0x0600569C RID: 22172 RVA: 0x00131B1E File Offset: 0x0012FD1E
		// (set) Token: 0x0600569D RID: 22173 RVA: 0x00131B26 File Offset: 0x0012FD26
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

		// Token: 0x0600569E RID: 22174 RVA: 0x00131B2F File Offset: 0x0012FD2F
		public override string ToString()
		{
			return this._value;
		}

		// Token: 0x0600569F RID: 22175 RVA: 0x00131B37 File Offset: 0x0012FD37
		public static SoapNotation Parse(string value)
		{
			return new SoapNotation(value);
		}

		// Token: 0x04002768 RID: 10088
		private string _value;
	}
}
