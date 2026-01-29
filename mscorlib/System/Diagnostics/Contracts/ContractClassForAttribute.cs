using System;

namespace System.Diagnostics.Contracts
{
	// Token: 0x020003DF RID: 991
	[Conditional("CONTRACTS_FULL")]
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
	[__DynamicallyInvokable]
	public sealed class ContractClassForAttribute : Attribute
	{
		// Token: 0x060032C8 RID: 13000 RVA: 0x000C1CD2 File Offset: 0x000BFED2
		[__DynamicallyInvokable]
		public ContractClassForAttribute(Type typeContractsAreFor)
		{
			this._typeIAmAContractFor = typeContractsAreFor;
		}

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x060032C9 RID: 13001 RVA: 0x000C1CE1 File Offset: 0x000BFEE1
		[__DynamicallyInvokable]
		public Type TypeContractsAreFor
		{
			[__DynamicallyInvokable]
			get
			{
				return this._typeIAmAContractFor;
			}
		}

		// Token: 0x0400164D RID: 5709
		private Type _typeIAmAContractFor;
	}
}
