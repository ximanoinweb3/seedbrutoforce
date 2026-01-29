using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Remoting.Contexts
{
	// Token: 0x020007E0 RID: 2016
	[ComVisible(true)]
	public interface IContextProperty
	{
		// Token: 0x17000EA1 RID: 3745
		// (get) Token: 0x06005798 RID: 22424
		string Name { [SecurityCritical] get; }

		// Token: 0x06005799 RID: 22425
		[SecurityCritical]
		bool IsNewContextOK(Context newCtx);

		// Token: 0x0600579A RID: 22426
		[SecurityCritical]
		void Freeze(Context newContext);
	}
}
