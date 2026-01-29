using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007C1 RID: 1985
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapAnyUri : ISoapXsd
	{
		// Token: 0x17000E6A RID: 3690
		// (get) Token: 0x06005682 RID: 22146 RVA: 0x001319AD File Offset: 0x0012FBAD
		public static string XsdType
		{
			get
			{
				return "anyURI";
			}
		}

		// Token: 0x06005683 RID: 22147 RVA: 0x001319B4 File Offset: 0x0012FBB4
		public string GetXsdType()
		{
			return SoapAnyUri.XsdType;
		}

		// Token: 0x06005684 RID: 22148 RVA: 0x001319BB File Offset: 0x0012FBBB
		public SoapAnyUri()
		{
		}

		// Token: 0x06005685 RID: 22149 RVA: 0x001319C3 File Offset: 0x0012FBC3
		public SoapAnyUri(string value)
		{
			this._value = value;
		}

		// Token: 0x17000E6B RID: 3691
		// (get) Token: 0x06005686 RID: 22150 RVA: 0x001319D2 File Offset: 0x0012FBD2
		// (set) Token: 0x06005687 RID: 22151 RVA: 0x001319DA File Offset: 0x0012FBDA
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

		// Token: 0x06005688 RID: 22152 RVA: 0x001319E3 File Offset: 0x0012FBE3
		public override string ToString()
		{
			return this._value;
		}

		// Token: 0x06005689 RID: 22153 RVA: 0x001319EB File Offset: 0x0012FBEB
		public static SoapAnyUri Parse(string value)
		{
			return new SoapAnyUri(value);
		}

		// Token: 0x04002764 RID: 10084
		private string _value;
	}
}
