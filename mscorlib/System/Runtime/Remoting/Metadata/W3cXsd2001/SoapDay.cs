using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007B8 RID: 1976
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapDay : ISoapXsd
	{
		// Token: 0x17000E58 RID: 3672
		// (get) Token: 0x06005636 RID: 22070 RVA: 0x001311F0 File Offset: 0x0012F3F0
		public static string XsdType
		{
			get
			{
				return "gDay";
			}
		}

		// Token: 0x06005637 RID: 22071 RVA: 0x001311F7 File Offset: 0x0012F3F7
		public string GetXsdType()
		{
			return SoapDay.XsdType;
		}

		// Token: 0x06005638 RID: 22072 RVA: 0x001311FE File Offset: 0x0012F3FE
		public SoapDay()
		{
		}

		// Token: 0x06005639 RID: 22073 RVA: 0x00131211 File Offset: 0x0012F411
		public SoapDay(DateTime value)
		{
			this._value = value;
		}

		// Token: 0x17000E59 RID: 3673
		// (get) Token: 0x0600563A RID: 22074 RVA: 0x0013122B File Offset: 0x0012F42B
		// (set) Token: 0x0600563B RID: 22075 RVA: 0x00131233 File Offset: 0x0012F433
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

		// Token: 0x0600563C RID: 22076 RVA: 0x0013123C File Offset: 0x0012F43C
		public override string ToString()
		{
			return this._value.ToString("---dd", CultureInfo.InvariantCulture);
		}

		// Token: 0x0600563D RID: 22077 RVA: 0x00131253 File Offset: 0x0012F453
		public static SoapDay Parse(string value)
		{
			return new SoapDay(DateTime.ParseExact(value, SoapDay.formats, CultureInfo.InvariantCulture, DateTimeStyles.None));
		}

		// Token: 0x04002758 RID: 10072
		private DateTime _value = DateTime.MinValue;

		// Token: 0x04002759 RID: 10073
		private static string[] formats = new string[]
		{
			"---dd",
			"---ddzzz"
		};
	}
}
