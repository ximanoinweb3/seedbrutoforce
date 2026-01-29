using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x0200058F RID: 1423
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public sealed class AssemblyInformationalVersionAttribute : Attribute
	{
		// Token: 0x06004339 RID: 17209 RVA: 0x000F79A8 File Offset: 0x000F5BA8
		[__DynamicallyInvokable]
		public AssemblyInformationalVersionAttribute(string informationalVersion)
		{
			this.m_informationalVersion = informationalVersion;
		}

		// Token: 0x17000A00 RID: 2560
		// (get) Token: 0x0600433A RID: 17210 RVA: 0x000F79B7 File Offset: 0x000F5BB7
		[__DynamicallyInvokable]
		public string InformationalVersion
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_informationalVersion;
			}
		}

		// Token: 0x04001B4A RID: 6986
		private string m_informationalVersion;
	}
}
