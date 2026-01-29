using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007B7 RID: 1975
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapMonthDay : ISoapXsd
	{
		// Token: 0x17000E56 RID: 3670
		// (get) Token: 0x0600562D RID: 22061 RVA: 0x00131158 File Offset: 0x0012F358
		public static string XsdType
		{
			get
			{
				return "gMonthDay";
			}
		}

		// Token: 0x0600562E RID: 22062 RVA: 0x0013115F File Offset: 0x0012F35F
		public string GetXsdType()
		{
			return SoapMonthDay.XsdType;
		}

		// Token: 0x0600562F RID: 22063 RVA: 0x00131166 File Offset: 0x0012F366
		public SoapMonthDay()
		{
		}

		// Token: 0x06005630 RID: 22064 RVA: 0x00131179 File Offset: 0x0012F379
		public SoapMonthDay(DateTime value)
		{
			this._value = value;
		}

		// Token: 0x17000E57 RID: 3671
		// (get) Token: 0x06005631 RID: 22065 RVA: 0x00131193 File Offset: 0x0012F393
		// (set) Token: 0x06005632 RID: 22066 RVA: 0x0013119B File Offset: 0x0012F39B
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

		// Token: 0x06005633 RID: 22067 RVA: 0x001311A4 File Offset: 0x0012F3A4
		public override string ToString()
		{
			return this._value.ToString("'--'MM'-'dd", CultureInfo.InvariantCulture);
		}

		// Token: 0x06005634 RID: 22068 RVA: 0x001311BB File Offset: 0x0012F3BB
		public static SoapMonthDay Parse(string value)
		{
			return new SoapMonthDay(DateTime.ParseExact(value, SoapMonthDay.formats, CultureInfo.InvariantCulture, DateTimeStyles.None));
		}

		// Token: 0x04002756 RID: 10070
		private DateTime _value = DateTime.MinValue;

		// Token: 0x04002757 RID: 10071
		private static string[] formats = new string[]
		{
			"--MM-dd",
			"--MM-ddzzz"
		};
	}
}
