using System;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Serialization.Formatters
{
	// Token: 0x02000733 RID: 1843
	[ComVisible(true)]
	public interface ISoapMessage
	{
		// Token: 0x17000DA1 RID: 3489
		// (get) Token: 0x060051D0 RID: 20944
		// (set) Token: 0x060051D1 RID: 20945
		string[] ParamNames { get; set; }

		// Token: 0x17000DA2 RID: 3490
		// (get) Token: 0x060051D2 RID: 20946
		// (set) Token: 0x060051D3 RID: 20947
		object[] ParamValues { get; set; }

		// Token: 0x17000DA3 RID: 3491
		// (get) Token: 0x060051D4 RID: 20948
		// (set) Token: 0x060051D5 RID: 20949
		Type[] ParamTypes { get; set; }

		// Token: 0x17000DA4 RID: 3492
		// (get) Token: 0x060051D6 RID: 20950
		// (set) Token: 0x060051D7 RID: 20951
		string MethodName { get; set; }

		// Token: 0x17000DA5 RID: 3493
		// (get) Token: 0x060051D8 RID: 20952
		// (set) Token: 0x060051D9 RID: 20953
		string XmlNameSpace { get; set; }

		// Token: 0x17000DA6 RID: 3494
		// (get) Token: 0x060051DA RID: 20954
		// (set) Token: 0x060051DB RID: 20955
		Header[] Headers { get; set; }
	}
}
