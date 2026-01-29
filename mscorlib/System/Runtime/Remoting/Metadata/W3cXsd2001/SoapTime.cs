using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007B3 RID: 1971
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapTime : ISoapXsd
	{
		// Token: 0x17000E4B RID: 3659
		// (get) Token: 0x06005600 RID: 22016 RVA: 0x00130BF8 File Offset: 0x0012EDF8
		public static string XsdType
		{
			get
			{
				return "time";
			}
		}

		// Token: 0x06005601 RID: 22017 RVA: 0x00130BFF File Offset: 0x0012EDFF
		public string GetXsdType()
		{
			return SoapTime.XsdType;
		}

		// Token: 0x06005602 RID: 22018 RVA: 0x00130C06 File Offset: 0x0012EE06
		public SoapTime()
		{
		}

		// Token: 0x06005603 RID: 22019 RVA: 0x00130C19 File Offset: 0x0012EE19
		public SoapTime(DateTime value)
		{
			this._value = value;
		}

		// Token: 0x17000E4C RID: 3660
		// (get) Token: 0x06005604 RID: 22020 RVA: 0x00130C33 File Offset: 0x0012EE33
		// (set) Token: 0x06005605 RID: 22021 RVA: 0x00130C3B File Offset: 0x0012EE3B
		public DateTime Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = new DateTime(1, 1, 1, value.Hour, value.Minute, value.Second, value.Millisecond);
			}
		}

		// Token: 0x06005606 RID: 22022 RVA: 0x00130C67 File Offset: 0x0012EE67
		public override string ToString()
		{
			return this._value.ToString("HH:mm:ss.fffffffzzz", CultureInfo.InvariantCulture);
		}

		// Token: 0x06005607 RID: 22023 RVA: 0x00130C80 File Offset: 0x0012EE80
		public static SoapTime Parse(string value)
		{
			string s = value;
			if (value.EndsWith("Z", StringComparison.Ordinal))
			{
				s = value.Substring(0, value.Length - 1) + "-00:00";
			}
			return new SoapTime(DateTime.ParseExact(s, SoapTime.formats, CultureInfo.InvariantCulture, DateTimeStyles.None));
		}

		// Token: 0x0400274B RID: 10059
		private DateTime _value = DateTime.MinValue;

		// Token: 0x0400274C RID: 10060
		private static string[] formats = new string[]
		{
			"HH:mm:ss.fffffffzzz",
			"HH:mm:ss.ffff",
			"HH:mm:ss.ffffzzz",
			"HH:mm:ss.fff",
			"HH:mm:ss.fffzzz",
			"HH:mm:ss.ff",
			"HH:mm:ss.ffzzz",
			"HH:mm:ss.f",
			"HH:mm:ss.fzzz",
			"HH:mm:ss",
			"HH:mm:sszzz",
			"HH:mm:ss.fffff",
			"HH:mm:ss.fffffzzz",
			"HH:mm:ss.ffffff",
			"HH:mm:ss.ffffffzzz",
			"HH:mm:ss.fffffff",
			"HH:mm:ss.ffffffff",
			"HH:mm:ss.ffffffffzzz",
			"HH:mm:ss.fffffffff",
			"HH:mm:ss.fffffffffzzz",
			"HH:mm:ss.fffffffff",
			"HH:mm:ss.fffffffffzzz"
		};
	}
}
