using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007C0 RID: 1984
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapNegativeInteger : ISoapXsd
	{
		// Token: 0x17000E68 RID: 3688
		// (get) Token: 0x0600567A RID: 22138 RVA: 0x001318C5 File Offset: 0x0012FAC5
		public static string XsdType
		{
			get
			{
				return "negativeInteger";
			}
		}

		// Token: 0x0600567B RID: 22139 RVA: 0x001318CC File Offset: 0x0012FACC
		public string GetXsdType()
		{
			return SoapNegativeInteger.XsdType;
		}

		// Token: 0x0600567C RID: 22140 RVA: 0x001318D3 File Offset: 0x0012FAD3
		public SoapNegativeInteger()
		{
		}

		// Token: 0x0600567D RID: 22141 RVA: 0x001318DC File Offset: 0x0012FADC
		public SoapNegativeInteger(decimal value)
		{
			this._value = decimal.Truncate(value);
			if (value > -1m)
			{
				throw new RemotingException(string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Remoting_SOAPInteropxsdInvalid"), "xsd:negativeInteger", value));
			}
		}

		// Token: 0x17000E69 RID: 3689
		// (get) Token: 0x0600567E RID: 22142 RVA: 0x0013192D File Offset: 0x0012FB2D
		// (set) Token: 0x0600567F RID: 22143 RVA: 0x00131938 File Offset: 0x0012FB38
		public decimal Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = decimal.Truncate(value);
				if (this._value > -1m)
				{
					throw new RemotingException(string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Remoting_SOAPInteropxsdInvalid"), "xsd:negativeInteger", value));
				}
			}
		}

		// Token: 0x06005680 RID: 22144 RVA: 0x00131988 File Offset: 0x0012FB88
		public override string ToString()
		{
			return this._value.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x06005681 RID: 22145 RVA: 0x0013199A File Offset: 0x0012FB9A
		public static SoapNegativeInteger Parse(string value)
		{
			return new SoapNegativeInteger(decimal.Parse(value, NumberStyles.Integer, CultureInfo.InvariantCulture));
		}

		// Token: 0x04002763 RID: 10083
		private decimal _value;
	}
}
