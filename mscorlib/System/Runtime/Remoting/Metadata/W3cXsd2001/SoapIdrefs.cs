using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007C8 RID: 1992
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapIdrefs : ISoapXsd
	{
		// Token: 0x17000E7A RID: 3706
		// (get) Token: 0x060056C2 RID: 22210 RVA: 0x00131DBC File Offset: 0x0012FFBC
		public static string XsdType
		{
			get
			{
				return "IDREFS";
			}
		}

		// Token: 0x060056C3 RID: 22211 RVA: 0x00131DC3 File Offset: 0x0012FFC3
		public string GetXsdType()
		{
			return SoapIdrefs.XsdType;
		}

		// Token: 0x060056C4 RID: 22212 RVA: 0x00131DCA File Offset: 0x0012FFCA
		public SoapIdrefs()
		{
		}

		// Token: 0x060056C5 RID: 22213 RVA: 0x00131DD2 File Offset: 0x0012FFD2
		public SoapIdrefs(string value)
		{
			this._value = value;
		}

		// Token: 0x17000E7B RID: 3707
		// (get) Token: 0x060056C6 RID: 22214 RVA: 0x00131DE1 File Offset: 0x0012FFE1
		// (set) Token: 0x060056C7 RID: 22215 RVA: 0x00131DE9 File Offset: 0x0012FFE9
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

		// Token: 0x060056C8 RID: 22216 RVA: 0x00131DF2 File Offset: 0x0012FFF2
		public override string ToString()
		{
			return SoapType.Escape(this._value);
		}

		// Token: 0x060056C9 RID: 22217 RVA: 0x00131DFF File Offset: 0x0012FFFF
		public static SoapIdrefs Parse(string value)
		{
			return new SoapIdrefs(value);
		}

		// Token: 0x0400276D RID: 10093
		private string _value;
	}
}
