using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;
using System.Security;

namespace System.Runtime.Remoting.Activation
{
	// Token: 0x0200086E RID: 2158
	[ComVisible(true)]
	public interface IConstructionCallMessage : IMethodCallMessage, IMethodMessage, IMessage
	{
		// Token: 0x17000FF1 RID: 4081
		// (get) Token: 0x06005C04 RID: 23556
		// (set) Token: 0x06005C05 RID: 23557
		IActivator Activator { [SecurityCritical] get; [SecurityCritical] set; }

		// Token: 0x17000FF2 RID: 4082
		// (get) Token: 0x06005C06 RID: 23558
		object[] CallSiteActivationAttributes { [SecurityCritical] get; }

		// Token: 0x17000FF3 RID: 4083
		// (get) Token: 0x06005C07 RID: 23559
		string ActivationTypeName { [SecurityCritical] get; }

		// Token: 0x17000FF4 RID: 4084
		// (get) Token: 0x06005C08 RID: 23560
		Type ActivationType { [SecurityCritical] get; }

		// Token: 0x17000FF5 RID: 4085
		// (get) Token: 0x06005C09 RID: 23561
		IList ContextProperties { [SecurityCritical] get; }
	}
}
