using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x0200058D RID: 1421
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public sealed class AssemblyConfigurationAttribute : Attribute
	{
		// Token: 0x06004335 RID: 17205 RVA: 0x000F797A File Offset: 0x000F5B7A
		[__DynamicallyInvokable]
		public AssemblyConfigurationAttribute(string configuration)
		{
			this.m_configuration = configuration;
		}

		// Token: 0x170009FE RID: 2558
		// (get) Token: 0x06004336 RID: 17206 RVA: 0x000F7989 File Offset: 0x000F5B89
		[__DynamicallyInvokable]
		public string Configuration
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_configuration;
			}
		}

		// Token: 0x04001B48 RID: 6984
		private string m_configuration;
	}
}
