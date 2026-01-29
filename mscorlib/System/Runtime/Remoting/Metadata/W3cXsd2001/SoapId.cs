using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007CD RID: 1997
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapId : ISoapXsd
	{
		// Token: 0x17000E84 RID: 3716
		// (get) Token: 0x060056EA RID: 22250 RVA: 0x00131F33 File Offset: 0x00130133
		public static string XsdType
		{
			get
			{
				return "ID";
			}
		}

		// Token: 0x060056EB RID: 22251 RVA: 0x00131F3A File Offset: 0x0013013A
		public string GetXsdType()
		{
			return SoapId.XsdType;
		}

		// Token: 0x060056EC RID: 22252 RVA: 0x00131F41 File Offset: 0x00130141
		public SoapId()
		{
		}

		// Token: 0x060056ED RID: 22253 RVA: 0x00131F49 File Offset: 0x00130149
		public SoapId(string value)
		{
			this._value = value;
		}

		// Token: 0x17000E85 RID: 3717
		// (get) Token: 0x060056EE RID: 22254 RVA: 0x00131F58 File Offset: 0x00130158
		// (set) Token: 0x060056EF RID: 22255 RVA: 0x00131F60 File Offset: 0x00130160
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

		// Token: 0x060056F0 RID: 22256 RVA: 0x00131F69 File Offset: 0x00130169
		public override string ToString()
		{
			return SoapType.Escape(this._value);
		}

		// Token: 0x060056F1 RID: 22257 RVA: 0x00131F76 File Offset: 0x00130176
		public static SoapId Parse(string value)
		{
			return new SoapId(value);
		}

		// Token: 0x04002772 RID: 10098
		private string _value;
	}
}
