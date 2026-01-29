using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x020008C6 RID: 2246
	[__DynamicallyInvokable]
	public interface IAsyncStateMachine
	{
		// Token: 0x06005D0F RID: 23823
		[__DynamicallyInvokable]
		void MoveNext();

		// Token: 0x06005D10 RID: 23824
		[__DynamicallyInvokable]
		void SetStateMachine(IAsyncStateMachine stateMachine);
	}
}
