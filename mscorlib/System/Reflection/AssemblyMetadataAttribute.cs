using System;

namespace System.Reflection
{
	// Token: 0x02000597 RID: 1431
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true, Inherited = false)]
	[__DynamicallyInvokable]
	public sealed class AssemblyMetadataAttribute : Attribute
	{
		// Token: 0x0600434D RID: 17229 RVA: 0x000F7AA3 File Offset: 0x000F5CA3
		[__DynamicallyInvokable]
		public AssemblyMetadataAttribute(string key, string value)
		{
			this.m_key = key;
			this.m_value = value;
		}

		// Token: 0x17000A09 RID: 2569
		// (get) Token: 0x0600434E RID: 17230 RVA: 0x000F7AB9 File Offset: 0x000F5CB9
		[__DynamicallyInvokable]
		public string Key
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_key;
			}
		}

		// Token: 0x17000A0A RID: 2570
		// (get) Token: 0x0600434F RID: 17231 RVA: 0x000F7AC1 File Offset: 0x000F5CC1
		[__DynamicallyInvokable]
		public string Value
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_value;
			}
		}

		// Token: 0x04001B52 RID: 6994
		private string m_key;

		// Token: 0x04001B53 RID: 6995
		private string m_value;
	}
}
