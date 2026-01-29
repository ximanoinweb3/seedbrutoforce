using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007B5 RID: 1973
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapYearMonth : ISoapXsd
	{
		// Token: 0x17000E50 RID: 3664
		// (get) Token: 0x06005615 RID: 22037 RVA: 0x00130F10 File Offset: 0x0012F110
		public static string XsdType
		{
			get
			{
				return "gYearMonth";
			}
		}

		// Token: 0x06005616 RID: 22038 RVA: 0x00130F17 File Offset: 0x0012F117
		public string GetXsdType()
		{
			return SoapYearMonth.XsdType;
		}

		// Token: 0x06005617 RID: 22039 RVA: 0x00130F1E File Offset: 0x0012F11E
		public SoapYearMonth()
		{
		}

		// Token: 0x06005618 RID: 22040 RVA: 0x00130F31 File Offset: 0x0012F131
		public SoapYearMonth(DateTime value)
		{
			this._value = value;
		}

		// Token: 0x06005619 RID: 22041 RVA: 0x00130F4B File Offset: 0x0012F14B
		public SoapYearMonth(DateTime value, int sign)
		{
			this._value = value;
			this._sign = sign;
		}

		// Token: 0x17000E51 RID: 3665
		// (get) Token: 0x0600561A RID: 22042 RVA: 0x00130F6C File Offset: 0x0012F16C
		// (set) Token: 0x0600561B RID: 22043 RVA: 0x00130F74 File Offset: 0x0012F174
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

		// Token: 0x17000E52 RID: 3666
		// (get) Token: 0x0600561C RID: 22044 RVA: 0x00130F7D File Offset: 0x0012F17D
		// (set) Token: 0x0600561D RID: 22045 RVA: 0x00130F85 File Offset: 0x0012F185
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

		// Token: 0x0600561E RID: 22046 RVA: 0x00130F8E File Offset: 0x0012F18E
		public override string ToString()
		{
			if (this._sign < 0)
			{
				return this._value.ToString("'-'yyyy-MM", CultureInfo.InvariantCulture);
			}
			return this._value.ToString("yyyy-MM", CultureInfo.InvariantCulture);
		}

		// Token: 0x0600561F RID: 22047 RVA: 0x00130FC4 File Offset: 0x0012F1C4
		public static SoapYearMonth Parse(string value)
		{
			int sign = 0;
			if (value[0] == '-')
			{
				sign = -1;
			}
			return new SoapYearMonth(DateTime.ParseExact(value, SoapYearMonth.formats, CultureInfo.InvariantCulture, DateTimeStyles.None), sign);
		}

		// Token: 0x04002750 RID: 10064
		private DateTime _value = DateTime.MinValue;

		// Token: 0x04002751 RID: 10065
		private int _sign;

		// Token: 0x04002752 RID: 10066
		private static string[] formats = new string[]
		{
			"yyyy-MM",
			"'+'yyyy-MM",
			"'-'yyyy-MM",
			"yyyy-MMzzz",
			"'+'yyyy-MMzzz",
			"'-'yyyy-MMzzz"
		};
	}
}
