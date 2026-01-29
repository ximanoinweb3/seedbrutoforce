using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x02000589 RID: 1417
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public sealed class AssemblyProductAttribute : Attribute
	{
		// Token: 0x0600432D RID: 17197 RVA: 0x000F791E File Offset: 0x000F5B1E
		[__DynamicallyInvokable]
		public AssemblyProductAttribute(string product)
		{
			this.m_product = product;
		}

		// Token: 0x170009FA RID: 2554
		// (get) Token: 0x0600432E RID: 17198 RVA: 0x000F792D File Offset: 0x000F5B2D
		[__DynamicallyInvokable]
		public string Product
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_product;
			}
		}

		// Token: 0x04001B44 RID: 6980
		private string m_product;
	}
}
