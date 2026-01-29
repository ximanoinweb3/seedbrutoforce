using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007B6 RID: 1974
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapYear : ISoapXsd
	{
		// Token: 0x17000E53 RID: 3667
		// (get) Token: 0x06005621 RID: 22049 RVA: 0x00131034 File Offset: 0x0012F234
		public static string XsdType
		{
			get
			{
				return "gYear";
			}
		}

		// Token: 0x06005622 RID: 22050 RVA: 0x0013103B File Offset: 0x0012F23B
		public string GetXsdType()
		{
			return SoapYear.XsdType;
		}

		// Token: 0x06005623 RID: 22051 RVA: 0x00131042 File Offset: 0x0012F242
		public SoapYear()
		{
		}

		// Token: 0x06005624 RID: 22052 RVA: 0x00131055 File Offset: 0x0012F255
		public SoapYear(DateTime value)
		{
			this._value = value;
		}

		// Token: 0x06005625 RID: 22053 RVA: 0x0013106F File Offset: 0x0012F26F
		public SoapYear(DateTime value, int sign)
		{
			this._value = value;
			this._sign = sign;
		}

		// Token: 0x17000E54 RID: 3668
		// (get) Token: 0x06005626 RID: 22054 RVA: 0x00131090 File Offset: 0x0012F290
		// (set) Token: 0x06005627 RID: 22055 RVA: 0x00131098 File Offset: 0x0012F298
		public DateTime Value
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

		// Token: 0x17000E55 RID: 3669
		// (get) Token: 0x06005628 RID: 22056 RVA: 0x001310A1 File Offset: 0x0012F2A1
		// (set) Token: 0x06005629 RID: 22057 RVA: 0x001310A9 File Offset: 0x0012F2A9
		public int Sign
		{
			get
			{
				return this._sign;
			}
			set
			{
				this._sign = value;
			}
		}

		// Token: 0x0600562A RID: 22058 RVA: 0x001310B2 File Offset: 0x0012F2B2
		public override string ToString()
		{
			if (this._sign < 0)
			{
				return this._value.ToString("'-'yyyy", CultureInfo.InvariantCulture);
			}
			return this._value.ToString("yyyy", CultureInfo.InvariantCulture);
		}

		// Token: 0x0600562B RID: 22059 RVA: 0x001310E8 File Offset: 0x0012F2E8
		public static SoapYear Parse(string value)
		{
			int sign = 0;
			if (value[0] == '-')
			{
				sign = -1;
			}
			return new SoapYear(DateTime.ParseExact(value, SoapYear.formats, CultureInfo.InvariantCulture, DateTimeStyles.None), sign);
		}

		// Token: 0x04002753 RID: 10067
		private DateTime _value = DateTime.MinValue;

		// Token: 0x04002754 RID: 10068
		private int _sign;

		// Token: 0x04002755 RID: 10069
		private static string[] formats = new string[]
		{
			"yyyy",
			"'+'yyyy",
			"'-'yyyy",
			"yyyyzzz",
			"'+'yyyyzzz",
			"'-'yyyyzzz"
		};
	}
}
