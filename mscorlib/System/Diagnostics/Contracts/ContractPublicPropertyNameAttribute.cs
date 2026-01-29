using System;

namespace System.Diagnostics.Contracts
{
	// Token: 0x020003E4 RID: 996
	[Conditional("CONTRACTS_FULL")]
	[AttributeUsage(AttributeTargets.Field)]
	[__DynamicallyInvokable]
	public sealed class ContractPublicPropertyNameAttribute : Attribute
	{
		// Token: 0x060032CF RID: 13007 RVA: 0x000C1D18 File Offset: 0x000BFF18
		[__DynamicallyInvokable]
		public ContractPublicPropertyNameAttribute(string name)
		{
			this._publicName = name;
		}

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x060032D0 RID: 13008 RVA: 0x000C1D27 File Offset: 0x000BFF27
		[__DynamicallyInvokable]
		public string Name
		{
			[__DynamicallyInvokable]
			get
			{
				return this._publicName;
			}
		}

		// Token: 0x0400164F RID: 5711
		private string _publicName;
	}
}
