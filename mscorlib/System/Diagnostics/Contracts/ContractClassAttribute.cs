using System;

namespace System.Diagnostics.Contracts
{
	// Token: 0x020003DE RID: 990
	[Conditional("CONTRACTS_FULL")]
	[Conditional("DEBUG")]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface | AttributeTargets.Delegate, AllowMultiple = false, Inherited = false)]
	[__DynamicallyInvokable]
	public sealed class ContractClassAttribute : Attribute
	{
		// Token: 0x060032C6 RID: 12998 RVA: 0x000C1CBB File Offset: 0x000BFEBB
		[__DynamicallyInvokable]
		public ContractClassAttribute(Type typeContainingContracts)
		{
			this._typeWithContracts = typeContainingContracts;
		}

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x060032C7 RID: 12999 RVA: 0x000C1CCA File Offset: 0x000BFECA
		[__DynamicallyInvokable]
		public Type TypeContainingContracts
		{
			[__DynamicallyInvokable]
			get
			{
				return this._typeWithContracts;
			}
		}

		// Token: 0x0400164C RID: 5708
		private Type _typeWithContracts;
	}
}
