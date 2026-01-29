using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007BF RID: 1983
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapNonNegativeInteger : ISoapXsd
	{
		// Token: 0x17000E66 RID: 3686
		// (get) Token: 0x06005672 RID: 22130 RVA: 0x001317D9 File Offset: 0x0012F9D9
		public static string XsdType
		{
			get
			{
				return "nonNegativeInteger";
			}
		}

		// Token: 0x06005673 RID: 22131 RVA: 0x001317E0 File Offset: 0x0012F9E0
		public string GetXsdType()
		{
			return SoapNonNegativeInteger.XsdType;
		}

		// Token: 0x06005674 RID: 22132 RVA: 0x001317E7 File Offset: 0x0012F9E7
		public SoapNonNegativeInteger()
		{
		}

		// Token: 0x06005675 RID: 22133 RVA: 0x001317F0 File Offset: 0x0012F9F0
		public SoapNonNegativeInteger(decimal value)
		{
			this._value = decimal.Truncate(value);
			if (this._value < 0m)
			{
				throw new RemotingException(string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Remoting_SOAPInteropxsdInvalid"), "xsd:nonNegativeInteger", value));
			}
		}

		// Token: 0x17000E67 RID: 3687
		// (get) Token: 0x06005676 RID: 22134 RVA: 0x00131846 File Offset: 0x0012FA46
		// (set) Token: 0x06005677 RID: 22135 RVA: 0x00131850 File Offset: 0x0012FA50
		public decimal Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = decimal.Truncate(value);
				if (this._value < 0m)
				{
					throw new RemotingException(string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Remoting_SOAPInteropxsdInvalid"), "xsd:nonNegativeInteger", value));
				}
			}
		}

		// Token: 0x06005678 RID: 22136 RVA: 0x001318A0 File Offset: 0x0012FAA0
		public override string ToString()
		{
			return this._value.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x06005679 RID: 22137 RVA: 0x001318B2 File Offset: 0x0012FAB2
		public static SoapNonNegativeInteger Parse(string value)
		{
			return new SoapNonNegativeInteger(decimal.Parse(value, NumberStyles.Integer, CultureInfo.InvariantCulture));
		}

		// Token: 0x04002762 RID: 10082
		private decimal _value;
	}
}
