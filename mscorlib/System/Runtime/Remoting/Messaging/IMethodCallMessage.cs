using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x0200082E RID: 2094
	[ComVisible(true)]
	public interface IMethodCallMessage : IMethodMessage, IMessage
	{
		// Token: 0x17000F18 RID: 3864
		// (get) Token: 0x06005964 RID: 22884
		int InArgCount { [SecurityCritical] get; }

		// Token: 0x06005965 RID: 22885
		[SecurityCritical]
		string GetInArgName(int index);

		// Token: 0x06005966 RID: 22886
		[SecurityCritical]
		object GetInArg(int argNum);

		// Token: 0x17000F19 RID: 3865
		// (get) Token: 0x06005967 RID: 22887
		object[] InArgs { [SecurityCritical] get; }
	}
}
