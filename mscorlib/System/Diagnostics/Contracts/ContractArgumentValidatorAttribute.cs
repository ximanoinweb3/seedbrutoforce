using System;

namespace System.Diagnostics.Contracts
{
	// Token: 0x020003E5 RID: 997
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
	[Conditional("CONTRACTS_FULL")]
	[__DynamicallyInvokable]
	public sealed class ContractArgumentValidatorAttribute : Attribute
	{
		// Token: 0x060032D1 RID: 13009 RVA: 0x000C1D2F File Offset: 0x000BFF2F
		[__DynamicallyInvokable]
		public ContractArgumentValidatorAttribute()
		{
		}
	}
}
