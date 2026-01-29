using System;

namespace System.Diagnostics.Contracts
{
	// Token: 0x020003E0 RID: 992
	[Conditional("CONTRACTS_FULL")]
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
	[__DynamicallyInvokable]
	public sealed class ContractInvariantMethodAttribute : Attribute
	{
		// Token: 0x060032CA RID: 13002 RVA: 0x000C1CE9 File Offset: 0x000BFEE9
		[__DynamicallyInvokable]
		public ContractInvariantMethodAttribute()
		{
		}
	}
}
