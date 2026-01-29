using System;

namespace System.Diagnostics.Contracts
{
	// Token: 0x020003E6 RID: 998
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
	[Conditional("CONTRACTS_FULL")]
	[__DynamicallyInvokable]
	public sealed class ContractAbbreviatorAttribute : Attribute
	{
		// Token: 0x060032D2 RID: 13010 RVA: 0x000C1D37 File Offset: 0x000BFF37
		[__DynamicallyInvokable]
		public ContractAbbreviatorAttribute()
		{
		}
	}
}
