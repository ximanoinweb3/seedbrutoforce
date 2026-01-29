using System;

namespace System.Diagnostics.Contracts
{
	// Token: 0x020003DD RID: 989
	[Conditional("CONTRACTS_FULL")]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Event | AttributeTargets.Parameter | AttributeTargets.Delegate, AllowMultiple = false, Inherited = true)]
	[__DynamicallyInvokable]
	public sealed class PureAttribute : Attribute
	{
		// Token: 0x060032C5 RID: 12997 RVA: 0x000C1CB3 File Offset: 0x000BFEB3
		[__DynamicallyInvokable]
		public PureAttribute()
		{
		}
	}
}
