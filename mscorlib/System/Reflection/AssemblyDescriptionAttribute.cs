using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x0200058B RID: 1419
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public sealed class AssemblyDescriptionAttribute : Attribute
	{
		// Token: 0x06004331 RID: 17201 RVA: 0x000F794C File Offset: 0x000F5B4C
		[__DynamicallyInvokable]
		public AssemblyDescriptionAttribute(string description)
		{
			this.m_description = description;
		}

		// Token: 0x170009FC RID: 2556
		// (get) Token: 0x06004332 RID: 17202 RVA: 0x000F795B File Offset: 0x000F5B5B
		[__DynamicallyInvokable]
		public string Description
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_description;
			}
		}

		// Token: 0x04001B46 RID: 6982
		private string m_description;
	}
}
