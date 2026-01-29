using System;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;
using System.Security;

namespace System.Runtime.Remoting.Contexts
{
	// Token: 0x020007E5 RID: 2021
	[ComVisible(true)]
	public interface IContributeClientContextSink
	{
		// Token: 0x060057B2 RID: 22450
		[SecurityCritical]
		IMessageSink GetClientContextSink(IMessageSink nextSink);
	}
}
