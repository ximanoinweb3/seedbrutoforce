using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x0200082F RID: 2095
	[ComVisible(true)]
	public interface IMethodReturnMessage : IMethodMessage, IMessage
	{
		// Token: 0x17000F1A RID: 3866
		// (get) Token: 0x06005968 RID: 22888
		int OutArgCount { [SecurityCritical] get; }

		// Token: 0x06005969 RID: 22889
		[SecurityCritical]
		string GetOutArgName(int index);

		// Token: 0x0600596A RID: 22890
		[SecurityCritical]
		object GetOutArg(int argNum);

		// Token: 0x17000F1B RID: 3867
		// (get) Token: 0x0600596B RID: 22891
		object[] OutArgs { [SecurityCritical] get; }

		// Token: 0x17000F1C RID: 3868
		// (get) Token: 0x0600596C RID: 22892
		Exception Exception { [SecurityCritical] get; }

		// Token: 0x17000F1D RID: 3869
		// (get) Token: 0x0600596D RID: 22893
		object ReturnValue { [SecurityCritical] get; }
	}
}
