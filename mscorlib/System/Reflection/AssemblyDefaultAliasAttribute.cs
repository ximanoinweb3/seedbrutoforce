using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x0200058E RID: 1422
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public sealed class AssemblyDefaultAliasAttribute : Attribute
	{
		// Token: 0x06004337 RID: 17207 RVA: 0x000F7991 File Offset: 0x000F5B91
		[__DynamicallyInvokable]
		public AssemblyDefaultAliasAttribute(string defaultAlias)
		{
			this.m_defaultAlias = defaultAlias;
		}

		// Token: 0x170009FF RID: 2559
		// (get) Token: 0x06004338 RID: 17208 RVA: 0x000F79A0 File Offset: 0x000F5BA0
		[__DynamicallyInvokable]
		public string DefaultAlias
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_defaultAlias;
			}
		}

		// Token: 0x04001B49 RID: 6985
		private string m_defaultAlias;
	}
}
