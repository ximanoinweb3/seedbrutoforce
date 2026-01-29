using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007B9 RID: 1977
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapMonth : ISoapXsd
	{
		// Token: 0x17000E5A RID: 3674
		// (get) Token: 0x0600563F RID: 22079 RVA: 0x00131288 File Offset: 0x0012F488
		public static string XsdType
		{
			get
			{
				return "gMonth";
			}
		}

		// Token: 0x06005640 RID: 22080 RVA: 0x0013128F File Offset: 0x0012F48F
		public string GetXsdType()
		{
			return SoapMonth.XsdType;
		}

		// Token: 0x06005641 RID: 22081 RVA: 0x00131296 File Offset: 0x0012F496
		public SoapMonth()
		{
		}

		// Token: 0x06005642 RID: 22082 RVA: 0x001312A9 File Offset: 0x0012F4A9
		public SoapMonth(DateTime value)
		{
			this._value = value;
		}

		// Token: 0x17000E5B RID: 3675
		// (get) Token: 0x06005643 RID: 22083 RVA: 0x001312C3 File Offset: 0x0012F4C3
		// (set) Token: 0x06005644 RID: 22084 RVA: 0x001312CB File Offset: 0x0012F4CB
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

		// Token: 0x06005645 RID: 22085 RVA: 0x001312D4 File Offset: 0x0012F4D4
		public override string ToString()
		{
			return this._value.ToString("--MM--", CultureInfo.InvariantCulture);
		}

		// Token: 0x06005646 RID: 22086 RVA: 0x001312EB File Offset: 0x0012F4EB
		public static SoapMonth Parse(string value)
		{
			return new SoapMonth(DateTime.ParseExact(value, SoapMonth.formats, CultureInfo.InvariantCulture, DateTimeStyles.None));
		}

		// Token: 0x0400275A RID: 10074
		private DateTime _value = DateTime.MinValue;

		// Token: 0x0400275B RID: 10075
		private static string[] formats = new string[]
		{
			"--MM--",
			"--MM--zzz"
		};
	}
}
