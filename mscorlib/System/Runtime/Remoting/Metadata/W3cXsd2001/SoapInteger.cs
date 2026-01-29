using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007BC RID: 1980
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapInteger : ISoapXsd
	{
		// Token: 0x17000E60 RID: 3680
		// (get) Token: 0x0600565A RID: 22106 RVA: 0x0013159C File Offset: 0x0012F79C
		public static string XsdType
		{
			get
			{
				return "integer";
			}
		}

		// Token: 0x0600565B RID: 22107 RVA: 0x001315A3 File Offset: 0x0012F7A3
		public string GetXsdType()
		{
			return SoapInteger.XsdType;
		}

		// Token: 0x0600565C RID: 22108 RVA: 0x001315AA File Offset: 0x0012F7AA
		public SoapInteger()
		{
		}

		// Token: 0x0600565D RID: 22109 RVA: 0x001315B2 File Offset: 0x0012F7B2
		public SoapInteger(decimal value)
		{
			this._value = decimal.Truncate(value);
		}

		// Token: 0x17000E61 RID: 3681
		// (get) Token: 0x0600565E RID: 22110 RVA: 0x001315C6 File Offset: 0x0012F7C6
		// (set) Token: 0x0600565F RID: 22111 RVA: 0x001315CE File Offset: 0x0012F7CE
		public decimal Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = decimal.Truncate(value);
			}
		}

		// Token: 0x06005660 RID: 22112 RVA: 0x001315DC File Offset: 0x0012F7DC
		public override string ToString()
		{
			return this._value.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x06005661 RID: 22113 RVA: 0x001315EE File Offset: 0x0012F7EE
		public static SoapInteger Parse(string value)
		{
			return new SoapInteger(decimal.Parse(value, NumberStyles.Integer, CultureInfo.InvariantCulture));
		}

		// Token: 0x0400275F RID: 10079
		private decimal _value;
	}
}
