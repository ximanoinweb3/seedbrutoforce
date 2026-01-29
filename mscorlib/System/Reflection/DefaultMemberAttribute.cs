using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020005B3 RID: 1459
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public sealed class DefaultMemberAttribute : Attribute
	{
		// Token: 0x0600448A RID: 17546 RVA: 0x000FC782 File Offset: 0x000FA982
		[__DynamicallyInvokable]
		public DefaultMemberAttribute(string memberName)
		{
			this.m_memberName = memberName;
		}

		// Token: 0x17000A46 RID: 2630
		// (get) Token: 0x0600448B RID: 17547 RVA: 0x000FC791 File Offset: 0x000FA991
		[__DynamicallyInvokable]
		public string MemberName
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_memberName;
			}
		}

		// Token: 0x04001BD8 RID: 7128
		private string m_memberName;
	}
}
