using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007BE RID: 1982
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapNonPositiveInteger : ISoapXsd
	{
		// Token: 0x17000E64 RID: 3684
		// (get) Token: 0x0600566A RID: 22122 RVA: 0x001316ED File Offset: 0x0012F8ED
		public static string XsdType
		{
			get
			{
				return "nonPositiveInteger";
			}
		}

		// Token: 0x0600566B RID: 22123 RVA: 0x001316F4 File Offset: 0x0012F8F4
		public string GetXsdType()
		{
			return SoapNonPositiveInteger.XsdType;
		}

		// Token: 0x0600566C RID: 22124 RVA: 0x001316FB File Offset: 0x0012F8FB
		public SoapNonPositiveInteger()
		{
		}

		// Token: 0x0600566D RID: 22125 RVA: 0x00131704 File Offset: 0x0012F904
		public SoapNonPositiveInteger(decimal value)
		{
			this._value = decimal.Truncate(value);
			if (this._value > 0m)
			{
				throw new RemotingException(string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Remoting_SOAPInteropxsdInvalid"), "xsd:nonPositiveInteger", value));
			}
		}

		// Token: 0x17000E65 RID: 3685
		// (get) Token: 0x0600566E RID: 22126 RVA: 0x0013175A File Offset: 0x0012F95A
		// (set) Token: 0x0600566F RID: 22127 RVA: 0x00131764 File Offset: 0x0012F964
		public decimal Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = decimal.Truncate(value);
				if (this._value > 0m)
				{
					throw new RemotingException(string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Remoting_SOAPInteropxsdInvalid"), "xsd:nonPositiveInteger", value));
				}
			}
		}

		// Token: 0x06005670 RID: 22128 RVA: 0x001317B4 File Offset: 0x0012F9B4
		public override string ToString()
		{
			return this._value.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x06005671 RID: 22129 RVA: 0x001317C6 File Offset: 0x0012F9C6
		public static SoapNonPositiveInteger Parse(string value)
		{
			return new SoapNonPositiveInteger(decimal.Parse(value, NumberStyles.Integer, CultureInfo.InvariantCulture));
		}

		// Token: 0x04002761 RID: 10081
		private decimal _value;
	}
}
