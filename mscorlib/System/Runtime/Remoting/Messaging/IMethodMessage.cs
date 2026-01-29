using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x0200082D RID: 2093
	[ComVisible(true)]
	public interface IMethodMessage : IMessage
	{
		// Token: 0x17000F0F RID: 3855
		// (get) Token: 0x06005959 RID: 22873
		string Uri { [SecurityCritical] get; }

		// Token: 0x17000F10 RID: 3856
		// (get) Token: 0x0600595A RID: 22874
		string MethodName { [SecurityCritical] get; }

		// Token: 0x17000F11 RID: 3857
		// (get) Token: 0x0600595B RID: 22875
		string TypeName { [SecurityCritical] get; }

		// Token: 0x17000F12 RID: 3858
		// (get) Token: 0x0600595C RID: 22876
		object MethodSignature { [SecurityCritical] get; }

		// Token: 0x17000F13 RID: 3859
		// (get) Token: 0x0600595D RID: 22877
		int ArgCount { [SecurityCritical] get; }

		// Token: 0x0600595E RID: 22878
		[SecurityCritical]
		string GetArgName(int index);

		// Token: 0x0600595F RID: 22879
		[SecurityCritical]
		object GetArg(int argNum);

		// Token: 0x17000F14 RID: 3860
		// (get) Token: 0x06005960 RID: 22880
		object[] Args { [SecurityCritical] get; }

		// Token: 0x17000F15 RID: 3861
		// (get) Token: 0x06005961 RID: 22881
		bool HasVarArgs { [SecurityCritical] get; }

		// Token: 0x17000F16 RID: 3862
		// (get) Token: 0x06005962 RID: 22882
		LogicalCallContext LogicalCallContext { [SecurityCritical] get; }

		// Token: 0x17000F17 RID: 3863
		// (get) Token: 0x06005963 RID: 22883
		MethodBase MethodBase { [SecurityCritical] get; }
	}
}
