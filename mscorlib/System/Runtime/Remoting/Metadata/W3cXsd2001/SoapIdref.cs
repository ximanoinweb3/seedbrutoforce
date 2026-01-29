using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007CE RID: 1998
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapIdref : ISoapXsd
	{
		// Token: 0x17000E86 RID: 3718
		// (get) Token: 0x060056F2 RID: 22258 RVA: 0x00131F7E File Offset: 0x0013017E
		public static string XsdType
		{
			get
			{
				return "IDREF";
			}
		}

		// Token: 0x060056F3 RID: 22259 RVA: 0x00131F85 File Offset: 0x00130185
		public string GetXsdType()
		{
			return SoapIdref.XsdType;
		}

		// Token: 0x060056F4 RID: 22260 RVA: 0x00131F8C File Offset: 0x0013018C
		public SoapIdref()
		{
		}

		// Token: 0x060056F5 RID: 22261 RVA: 0x00131F94 File Offset: 0x00130194
		public SoapIdref(string value)
		{
			this._value = value;
		}

		// Token: 0x17000E87 RID: 3719
		// (get) Token: 0x060056F6 RID: 22262 RVA: 0x00131FA3 File Offset: 0x001301A3
		// (set) Token: 0x060056F7 RID: 22263 RVA: 0x00131FAB File Offset: 0x001301AB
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

		// Token: 0x060056F8 RID: 22264 RVA: 0x00131FB4 File Offset: 0x001301B4
		public override string ToString()
		{
			return SoapType.Escape(this._value);
		}

		// Token: 0x060056F9 RID: 22265 RVA: 0x00131FC1 File Offset: 0x001301C1
		public static SoapIdref Parse(string value)
		{
			return new SoapIdref(value);
		}

		// Token: 0x04002773 RID: 10099
		private string _value;
	}
}
