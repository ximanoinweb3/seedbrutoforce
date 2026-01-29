using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x020008BD RID: 2237
	[AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = false)]
	[__DynamicallyInvokable]
	[Serializable]
	public class StateMachineAttribute : Attribute
	{
		// Token: 0x1700100E RID: 4110
		// (get) Token: 0x06005CDB RID: 23771 RVA: 0x00145AF9 File Offset: 0x00143CF9
		// (set) Token: 0x06005CDC RID: 23772 RVA: 0x00145B01 File Offset: 0x00143D01
		[__DynamicallyInvokable]
		public Type StateMachineType { [__DynamicallyInvokable] get; private set; }

		// Token: 0x06005CDD RID: 23773 RVA: 0x00145B0A File Offset: 0x00143D0A
		[__DynamicallyInvokable]
		public StateMachineAttribute(Type stateMachineType)
		{
			this.StateMachineType = stateMachineType;
		}
	}
}
