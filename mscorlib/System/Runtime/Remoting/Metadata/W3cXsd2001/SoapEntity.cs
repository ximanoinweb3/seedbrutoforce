using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007CF RID: 1999
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapEntity : ISoapXsd
	{
		// Token: 0x17000E88 RID: 3720
		// (get) Token: 0x060056FA RID: 22266 RVA: 0x00131FC9 File Offset: 0x001301C9
		public static string XsdType
		{
			get
			{
				return "ENTITY";
			}
		}

		// Token: 0x060056FB RID: 22267 RVA: 0x00131FD0 File Offset: 0x001301D0
		public string GetXsdType()
		{
			return SoapEntity.XsdType;
		}

		// Token: 0x060056FC RID: 22268 RVA: 0x00131FD7 File Offset: 0x001301D7
		public SoapEntity()
		{
		}

		// Token: 0x060056FD RID: 22269 RVA: 0x00131FDF File Offset: 0x001301DF
		public SoapEntity(string value)
		{
			this._value = value;
		}

		// Token: 0x17000E89 RID: 3721
		// (get) Token: 0x060056FE RID: 22270 RVA: 0x00131FEE File Offset: 0x001301EE
		// (set) Token: 0x060056FF RID: 22271 RVA: 0x00131FF6 File Offset: 0x001301F6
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

		// Token: 0x06005700 RID: 22272 RVA: 0x00131FFF File Offset: 0x001301FF
		public override string ToString()
		{
			return SoapType.Escape(this._value);
		}

		// Token: 0x06005701 RID: 22273 RVA: 0x0013200C File Offset: 0x0013020C
		public static SoapEntity Parse(string value)
		{
			return new SoapEntity(value);
		}

		// Token: 0x04002774 RID: 10100
		private string _value;
	}
}
