using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x0200085C RID: 2140
	[ComVisible(true)]
	[Serializable]
	public class Header
	{
		// Token: 0x06005B7C RID: 23420 RVA: 0x001404D3 File Offset: 0x0013E6D3
		public Header(string _Name, object _Value) : this(_Name, _Value, true)
		{
		}

		// Token: 0x06005B7D RID: 23421 RVA: 0x001404DE File Offset: 0x0013E6DE
		public Header(string _Name, object _Value, bool _MustUnderstand)
		{
			this.Name = _Name;
			this.Value = _Value;
			this.MustUnderstand = _MustUnderstand;
		}

		// Token: 0x06005B7E RID: 23422 RVA: 0x001404FB File Offset: 0x0013E6FB
		public Header(string _Name, object _Value, bool _MustUnderstand, string _HeaderNamespace)
		{
			this.Name = _Name;
			this.Value = _Value;
			this.MustUnderstand = _MustUnderstand;
			this.HeaderNamespace = _HeaderNamespace;
		}

		// Token: 0x04002918 RID: 10520
		public string Name;

		// Token: 0x04002919 RID: 10521
		public object Value;

		// Token: 0x0400291A RID: 10522
		public bool MustUnderstand;

		// Token: 0x0400291B RID: 10523
		public string HeaderNamespace;
	}
}
