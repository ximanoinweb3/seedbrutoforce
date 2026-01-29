using System;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Activation;
using System.Security;

namespace System.Runtime.Remoting.Contexts
{
	// Token: 0x020007DF RID: 2015
	[ComVisible(true)]
	public interface IContextAttribute
	{
		// Token: 0x06005796 RID: 22422
		[SecurityCritical]
		bool IsContextOK(Context ctx, IConstructionCallMessage msg);

		// Token: 0x06005797 RID: 22423
		[SecurityCritical]
		void GetPropertiesForNewContext(IConstructionCallMessage msg);
	}
}
