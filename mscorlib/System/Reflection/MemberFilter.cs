using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020005D3 RID: 1491
	// (Invoke) Token: 0x060045AB RID: 17835
	[ComVisible(true)]
	[Serializable]
	public delegate bool MemberFilter(MemberInfo m, object filterCriteria);
}
