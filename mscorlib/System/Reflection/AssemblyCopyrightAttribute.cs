using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x02000587 RID: 1415
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public sealed class AssemblyCopyrightAttribute : Attribute
	{
		// Token: 0x06004329 RID: 17193 RVA: 0x000F78F0 File Offset: 0x000F5AF0
		[__DynamicallyInvokable]
		public AssemblyCopyrightAttribute(string copyright)
		{
			this.m_copyright = copyright;
		}

		// Token: 0x170009F8 RID: 2552
		// (get) Token: 0x0600432A RID: 17194 RVA: 0x000F78FF File Offset: 0x000F5AFF
		[__DynamicallyInvokable]
		public string Copyright
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_copyright;
			}
		}

		// Token: 0x04001B42 RID: 6978
		private string m_copyright;
	}
}
