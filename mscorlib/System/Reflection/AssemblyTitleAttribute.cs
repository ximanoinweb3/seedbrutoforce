using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x0200058C RID: 1420
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public sealed class AssemblyTitleAttribute : Attribute
	{
		// Token: 0x06004333 RID: 17203 RVA: 0x000F7963 File Offset: 0x000F5B63
		[__DynamicallyInvokable]
		public AssemblyTitleAttribute(string title)
		{
			this.m_title = title;
		}

		// Token: 0x170009FD RID: 2557
		// (get) Token: 0x06004334 RID: 17204 RVA: 0x000F7972 File Offset: 0x000F5B72
		[__DynamicallyInvokable]
		public string Title
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_title;
			}
		}

		// Token: 0x04001B47 RID: 6983
		private string m_title;
	}
}
