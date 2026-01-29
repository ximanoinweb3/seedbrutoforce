using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007C6 RID: 1990
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapLanguage : ISoapXsd
	{
		// Token: 0x17000E76 RID: 3702
		// (get) Token: 0x060056B2 RID: 22194 RVA: 0x00131D26 File Offset: 0x0012FF26
		public static string XsdType
		{
			get
			{
				return "language";
			}
		}

		// Token: 0x060056B3 RID: 22195 RVA: 0x00131D2D File Offset: 0x0012FF2D
		public string GetXsdType()
		{
			return SoapLanguage.XsdType;
		}

		// Token: 0x060056B4 RID: 22196 RVA: 0x00131D34 File Offset: 0x0012FF34
		public SoapLanguage()
		{
		}

		// Token: 0x060056B5 RID: 22197 RVA: 0x00131D3C File Offset: 0x0012FF3C
		public SoapLanguage(string value)
		{
			this._value = value;
		}

		// Token: 0x17000E77 RID: 3703
		// (get) Token: 0x060056B6 RID: 22198 RVA: 0x00131D4B File Offset: 0x0012FF4B
		// (set) Token: 0x060056B7 RID: 22199 RVA: 0x00131D53 File Offset: 0x0012FF53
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

		// Token: 0x060056B8 RID: 22200 RVA: 0x00131D5C File Offset: 0x0012FF5C
		public override string ToString()
		{
			return SoapType.Escape(this._value);
		}

		// Token: 0x060056B9 RID: 22201 RVA: 0x00131D69 File Offset: 0x0012FF69
		public static SoapLanguage Parse(string value)
		{
			return new SoapLanguage(value);
		}

		// Token: 0x0400276B RID: 10091
		private string _value;
	}
}
