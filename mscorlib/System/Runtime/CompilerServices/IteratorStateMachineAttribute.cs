using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x020008BE RID: 2238
	[AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = false)]
	[__DynamicallyInvokable]
	[Serializable]
	public sealed class IteratorStateMachineAttribute : StateMachineAttribute
	{
		// Token: 0x06005CDE RID: 23774 RVA: 0x00145B19 File Offset: 0x00143D19
		[__DynamicallyInvokable]
		public IteratorStateMachineAttribute(Type stateMachineType) : base(stateMachineType)
		{
		}
	}
}
