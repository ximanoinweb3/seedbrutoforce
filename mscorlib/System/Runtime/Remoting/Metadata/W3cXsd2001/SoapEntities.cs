using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007C9 RID: 1993
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapEntities : ISoapXsd
	{
		// Token: 0x17000E7C RID: 3708
		// (get) Token: 0x060056CA RID: 22218 RVA: 0x00131E07 File Offset: 0x00130007
		public static string XsdType
		{
			get
			{
				return "ENTITIES";
			}
		}

		// Token: 0x060056CB RID: 22219 RVA: 0x00131E0E File Offset: 0x0013000E
		public string GetXsdType()
		{
			return SoapEntities.XsdType;
		}

		// Token: 0x060056CC RID: 22220 RVA: 0x00131E15 File Offset: 0x00130015
		public SoapEntities()
		{
		}

		// Token: 0x060056CD RID: 22221 RVA: 0x00131E1D File Offset: 0x0013001D
		public SoapEntities(string value)
		{
			this._value = value;
		}

		// Token: 0x17000E7D RID: 3709
		// (get) Token: 0x060056CE RID: 22222 RVA: 0x00131E2C File Offset: 0x0013002C
		// (set) Token: 0x060056CF RID: 22223 RVA: 0x00131E34 File Offset: 0x00130034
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

		// Token: 0x060056D0 RID: 22224 RVA: 0x00131E3D File Offset: 0x0013003D
		public override string ToString()
		{
			return SoapType.Escape(this._value);
		}

		// Token: 0x060056D1 RID: 22225 RVA: 0x00131E4A File Offset: 0x0013004A
		public static SoapEntities Parse(string value)
		{
			return new SoapEntities(value);
		}

		// Token: 0x0400276E RID: 10094
		private string _value;
	}
}
