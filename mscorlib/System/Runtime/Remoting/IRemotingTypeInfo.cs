using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Remoting
{
	// Token: 0x02000788 RID: 1928
	[ComVisible(true)]
	public interface IRemotingTypeInfo
	{
		// Token: 0x17000DFE RID: 3582
		// (get) Token: 0x0600545C RID: 21596
		// (set) Token: 0x0600545D RID: 21597
		string TypeName { [SecurityCritical] get; [SecurityCritical] set; }

		// Token: 0x0600545E RID: 21598
		[SecurityCritical]
		bool CanCastTo(Type fromType, object o);
	}
}
