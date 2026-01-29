using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007C7 RID: 1991
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapName : ISoapXsd
	{
		// Token: 0x17000E78 RID: 3704
		// (get) Token: 0x060056BA RID: 22202 RVA: 0x00131D71 File Offset: 0x0012FF71
		public static string XsdType
		{
			get
			{
				return "Name";
			}
		}

		// Token: 0x060056BB RID: 22203 RVA: 0x00131D78 File Offset: 0x0012FF78
		public string GetXsdType()
		{
			return SoapName.XsdType;
		}

		// Token: 0x060056BC RID: 22204 RVA: 0x00131D7F File Offset: 0x0012FF7F
		public SoapName()
		{
		}

		// Token: 0x060056BD RID: 22205 RVA: 0x00131D87 File Offset: 0x0012FF87
		public SoapName(string value)
		{
			this._value = value;
		}

		// Token: 0x17000E79 RID: 3705
		// (get) Token: 0x060056BE RID: 22206 RVA: 0x00131D96 File Offset: 0x0012FF96
		// (set) Token: 0x060056BF RID: 22207 RVA: 0x00131D9E File Offset: 0x0012FF9E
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

		// Token: 0x060056C0 RID: 22208 RVA: 0x00131DA7 File Offset: 0x0012FFA7
		public override string ToString()
		{
			return SoapType.Escape(this._value);
		}

		// Token: 0x060056C1 RID: 22209 RVA: 0x00131DB4 File Offset: 0x0012FFB4
		public static SoapName Parse(string value)
		{
			return new SoapName(value);
		}

		// Token: 0x0400276C RID: 10092
		private string _value;
	}
}
