using System;

namespace System.Runtime.Versioning
{
	// Token: 0x020006F1 RID: 1777
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Module | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Event | AttributeTargets.Interface | AttributeTargets.Delegate, AllowMultiple = false, Inherited = false)]
	public sealed class ComponentGuaranteesAttribute : Attribute
	{
		// Token: 0x0600502C RID: 20524 RVA: 0x0011A26C File Offset: 0x0011846C
		public ComponentGuaranteesAttribute(ComponentGuaranteesOptions guarantees)
		{
			this._guarantees = guarantees;
		}

		// Token: 0x17000D52 RID: 3410
		// (get) Token: 0x0600502D RID: 20525 RVA: 0x0011A27B File Offset: 0x0011847B
		public ComponentGuaranteesOptions Guarantees
		{
			get
			{
				return this._guarantees;
			}
		}

		// Token: 0x04002353 RID: 9043
		private ComponentGuaranteesOptions _guarantees;
	}
}
