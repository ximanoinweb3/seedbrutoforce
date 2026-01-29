using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x02000593 RID: 1427
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public sealed class AssemblyKeyFileAttribute : Attribute
	{
		// Token: 0x06004341 RID: 17217 RVA: 0x000F7A12 File Offset: 0x000F5C12
		[__DynamicallyInvokable]
		public AssemblyKeyFileAttribute(string keyFile)
		{
			this.m_keyFile = keyFile;
		}

		// Token: 0x17000A04 RID: 2564
		// (get) Token: 0x06004342 RID: 17218 RVA: 0x000F7A21 File Offset: 0x000F5C21
		[__DynamicallyInvokable]
		public string KeyFile
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_keyFile;
			}
		}

		// Token: 0x04001B4E RID: 6990
		private string m_keyFile;
	}
}
