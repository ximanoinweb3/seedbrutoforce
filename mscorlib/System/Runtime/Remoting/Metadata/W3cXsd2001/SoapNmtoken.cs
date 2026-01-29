using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007CA RID: 1994
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapNmtoken : ISoapXsd
	{
		// Token: 0x17000E7E RID: 3710
		// (get) Token: 0x060056D2 RID: 22226 RVA: 0x00131E52 File Offset: 0x00130052
		public static string XsdType
		{
			get
			{
				return "NMTOKEN";
			}
		}

		// Token: 0x060056D3 RID: 22227 RVA: 0x00131E59 File Offset: 0x00130059
		public string GetXsdType()
		{
			return SoapNmtoken.XsdType;
		}

		// Token: 0x060056D4 RID: 22228 RVA: 0x00131E60 File Offset: 0x00130060
		public SoapNmtoken()
		{
		}

		// Token: 0x060056D5 RID: 22229 RVA: 0x00131E68 File Offset: 0x00130068
		public SoapNmtoken(string value)
		{
			this._value = value;
		}

		// Token: 0x17000E7F RID: 3711
		// (get) Token: 0x060056D6 RID: 22230 RVA: 0x00131E77 File Offset: 0x00130077
		// (set) Token: 0x060056D7 RID: 22231 RVA: 0x00131E7F File Offset: 0x0013007F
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

		// Token: 0x060056D8 RID: 22232 RVA: 0x00131E88 File Offset: 0x00130088
		public override string ToString()
		{
			return SoapType.Escape(this._value);
		}

		// Token: 0x060056D9 RID: 22233 RVA: 0x00131E95 File Offset: 0x00130095
		public static SoapNmtoken Parse(string value)
		{
			return new SoapNmtoken(value);
		}

		// Token: 0x0400276F RID: 10095
		private string _value;
	}
}
