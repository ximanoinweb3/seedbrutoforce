using System;
using System.Diagnostics;

namespace System.Runtime.Versioning
{
	// Token: 0x020006F2 RID: 1778
	[AttributeUsage(AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property, Inherited = false)]
	[Conditional("RESOURCE_ANNOTATION_WORK")]
	public sealed class ResourceConsumptionAttribute : Attribute
	{
		// Token: 0x0600502E RID: 20526 RVA: 0x0011A283 File Offset: 0x00118483
		public ResourceConsumptionAttribute(ResourceScope resourceScope)
		{
			this._resourceScope = resourceScope;
			this._consumptionScope = this._resourceScope;
		}

		// Token: 0x0600502F RID: 20527 RVA: 0x0011A29E File Offset: 0x0011849E
		public ResourceConsumptionAttribute(ResourceScope resourceScope, ResourceScope consumptionScope)
		{
			this._resourceScope = resourceScope;
			this._consumptionScope = consumptionScope;
		}

		// Token: 0x17000D53 RID: 3411
		// (get) Token: 0x06005030 RID: 20528 RVA: 0x0011A2B4 File Offset: 0x001184B4
		public ResourceScope ResourceScope
		{
			get
			{
				return this._resourceScope;
			}
		}

		// Token: 0x17000D54 RID: 3412
		// (get) Token: 0x06005031 RID: 20529 RVA: 0x0011A2BC File Offset: 0x001184BC
		public ResourceScope ConsumptionScope
		{
			get
			{
				return this._consumptionScope;
			}
		}

		// Token: 0x04002354 RID: 9044
		private ResourceScope _consumptionScope;

		// Token: 0x04002355 RID: 9045
		private ResourceScope _resourceScope;
	}
}
