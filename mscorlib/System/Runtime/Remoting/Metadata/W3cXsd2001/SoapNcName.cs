using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007CC RID: 1996
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapNcName : ISoapXsd
	{
		// Token: 0x17000E82 RID: 3714
		// (get) Token: 0x060056E2 RID: 22242 RVA: 0x00131EE8 File Offset: 0x001300E8
		public static string XsdType
		{
			get
			{
				return "NCName";
			}
		}

		// Token: 0x060056E3 RID: 22243 RVA: 0x00131EEF File Offset: 0x001300EF
		public string GetXsdType()
		{
			return SoapNcName.XsdType;
		}

		// Token: 0x060056E4 RID: 22244 RVA: 0x00131EF6 File Offset: 0x001300F6
		public SoapNcName()
		{
		}

		// Token: 0x060056E5 RID: 22245 RVA: 0x00131EFE File Offset: 0x001300FE
		public SoapNcName(string value)
		{
			this._value = value;
		}

		// Token: 0x17000E83 RID: 3715
		// (get) Token: 0x060056E6 RID: 22246 RVA: 0x00131F0D File Offset: 0x0013010D
		// (set) Token: 0x060056E7 RID: 22247 RVA: 0x00131F15 File Offset: 0x00130115
		public string Value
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

		// Token: 0x060056E8 RID: 22248 RVA: 0x00131F1E File Offset: 0x0013011E
		public override string ToString()
		{
			return SoapType.Escape(this._value);
		}

		// Token: 0x060056E9 RID: 22249 RVA: 0x00131F2B File Offset: 0x0013012B
		public static SoapNcName Parse(string value)
		{
			return new SoapNcName(value);
		}

		// Token: 0x04002771 RID: 10097
		private string _value;
	}
}
