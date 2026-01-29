using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Remoting.Activation
{
	// Token: 0x0200086C RID: 2156
	[ComVisible(true)]
	public interface IActivator
	{
		// Token: 0x17000FEF RID: 4079
		// (get) Token: 0x06005C00 RID: 23552
		// (set) Token: 0x06005C01 RID: 23553
		IActivator NextActivator { [SecurityCritical] get; [SecurityCritical] set; }

		// Token: 0x06005C02 RID: 23554
		[SecurityCritical]
		IConstructionReturnMessage Activate(IConstructionCallMessage msg);

		// Token: 0x17000FF0 RID: 4080
		// (get) Token: 0x06005C03 RID: 23555
		ActivatorLevel Level { [SecurityCritical] get; }
	}
}
