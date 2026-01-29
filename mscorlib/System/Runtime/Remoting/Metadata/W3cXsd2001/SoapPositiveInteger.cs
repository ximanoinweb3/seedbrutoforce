using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007BD RID: 1981
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapPositiveInteger : ISoapXsd
	{
		// Token: 0x17000E62 RID: 3682
		// (get) Token: 0x06005662 RID: 22114 RVA: 0x00131601 File Offset: 0x0012F801
		public static string XsdType
		{
			get
			{
				return "positiveInteger";
			}
		}

		// Token: 0x06005663 RID: 22115 RVA: 0x00131608 File Offset: 0x0012F808
		public string GetXsdType()
		{
			return SoapPositiveInteger.XsdType;
		}

		// Token: 0x06005664 RID: 22116 RVA: 0x0013160F File Offset: 0x0012F80F
		public SoapPositiveInteger()
		{
		}

		// Token: 0x06005665 RID: 22117 RVA: 0x00131618 File Offset: 0x0012F818
		public SoapPositiveInteger(decimal value)
		{
			this._value = decimal.Truncate(value);
			if (this._value < 1m)
			{
				throw new RemotingException(string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Remoting_SOAPInteropxsdInvalid"), "xsd:positiveInteger", value));
			}
		}

		// Token: 0x17000E63 RID: 3683
		// (get) Token: 0x06005666 RID: 22118 RVA: 0x0013166E File Offset: 0x0012F86E
		// (set) Token: 0x06005667 RID: 22119 RVA: 0x00131678 File Offset: 0x0012F878
		public decimal Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = decimal.Truncate(value);
				if (this._value < 1m)
				{
					throw new RemotingException(string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Remoting_SOAPInteropxsdInvalid"), "xsd:positiveInteger", value));
				}
			}
		}

		// Token: 0x06005668 RID: 22120 RVA: 0x001316C8 File Offset: 0x0012F8C8
		public override string ToString()
		{
			return this._value.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x06005669 RID: 22121 RVA: 0x001316DA File Offset: 0x0012F8DA
		public static SoapPositiveInteger Parse(string value)
		{
			return new SoapPositiveInteger(decimal.Parse(value, NumberStyles.Integer, CultureInfo.InvariantCulture));
		}

		// Token: 0x04002760 RID: 10080
		private decimal _value;
	}
}
