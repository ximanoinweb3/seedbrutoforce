using System;

namespace System.Diagnostics.Contracts
{
	// Token: 0x020003E2 RID: 994
	[Conditional("CONTRACTS_FULL")]
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
	[__DynamicallyInvokable]
	public sealed class ContractRuntimeIgnoredAttribute : Attribute
	{
		// Token: 0x060032CC RID: 13004 RVA: 0x000C1CF9 File Offset: 0x000BFEF9
		[__DynamicallyInvokable]
		public ContractRuntimeIgnoredAttribute()
		{
		}
	}
}
