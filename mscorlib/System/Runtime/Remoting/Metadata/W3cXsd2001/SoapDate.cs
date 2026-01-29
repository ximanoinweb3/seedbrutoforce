using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007B4 RID: 1972
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapDate : ISoapXsd
	{
		// Token: 0x17000E4D RID: 3661
		// (get) Token: 0x06005609 RID: 22025 RVA: 0x00130DA6 File Offset: 0x0012EFA6
		public static string XsdType
		{
			get
			{
				return "date";
			}
		}

		// Token: 0x0600560A RID: 22026 RVA: 0x00130DAD File Offset: 0x0012EFAD
		public string GetXsdType()
		{
			return SoapDate.XsdType;
		}

		// Token: 0x0600560B RID: 22027 RVA: 0x00130DB4 File Offset: 0x0012EFB4
		public SoapDate()
		{
		}

		// Token: 0x0600560C RID: 22028 RVA: 0x00130DDC File Offset: 0x0012EFDC
		public SoapDate(DateTime value)
		{
			this._value = value;
		}

		// Token: 0x0600560D RID: 22029 RVA: 0x00130E0C File Offset: 0x0012F00C
		public SoapDate(DateTime value, int sign)
		{
			this._value = value;
			this._sign = sign;
		}

		// Token: 0x17000E4E RID: 3662
		// (get) Token: 0x0600560E RID: 22030 RVA: 0x00130E40 File Offset: 0x0012F040
		// (set) Token: 0x0600560F RID: 22031 RVA: 0x00130E48 File Offset: 0x0012F048
		public DateTime Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = value.Date;
			}
		}

		// Token: 0x17000E4F RID: 3663
		// (get) Token: 0x06005610 RID: 22032 RVA: 0x00130E57 File Offset: 0x0012F057
		// (set) Token: 0x06005611 RID: 22033 RVA: 0x00130E5F File Offset: 0x0012F05F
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

		// Token: 0x06005612 RID: 22034 RVA: 0x00130E68 File Offset: 0x0012F068
		public override string ToString()
		{
			if (this._sign < 0)
			{
				return this._value.ToString("'-'yyyy-MM-dd", CultureInfo.InvariantCulture);
			}
			return this._value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
		}

		// Token: 0x06005613 RID: 22035 RVA: 0x00130EA0 File Offset: 0x0012F0A0
		public static SoapDate Parse(string value)
		{
			int sign = 0;
			if (value[0] == '-')
			{
				sign = -1;
			}
			return new SoapDate(DateTime.ParseExact(value, SoapDate.formats, CultureInfo.InvariantCulture, DateTimeStyles.None), sign);
		}

		// Token: 0x0400274D RID: 10061
		private DateTime _value = DateTime.MinValue.Date;

		// Token: 0x0400274E RID: 10062
		private int _sign;

		// Token: 0x0400274F RID: 10063
		private static string[] formats = new string[]
		{
			"yyyy-MM-dd",
			"'+'yyyy-MM-dd",
			"'-'yyyy-MM-dd",
			"yyyy-MM-ddzzz",
			"'+'yyyy-MM-ddzzz",
			"'-'yyyy-MM-ddzzz"
		};
	}
}
