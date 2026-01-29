using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x02000596 RID: 1430
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public sealed class AssemblyFlagsAttribute : Attribute
	{
		// Token: 0x06004348 RID: 17224 RVA: 0x000F7A66 File Offset: 0x000F5C66
		[Obsolete("This constructor has been deprecated. Please use AssemblyFlagsAttribute(AssemblyNameFlags) instead. http://go.microsoft.com/fwlink/?linkid=14202")]
		[CLSCompliant(false)]
		public AssemblyFlagsAttribute(uint flags)
		{
			this.m_flags = (AssemblyNameFlags)flags;
		}

		// Token: 0x17000A07 RID: 2567
		// (get) Token: 0x06004349 RID: 17225 RVA: 0x000F7A75 File Offset: 0x000F5C75
		[Obsolete("This property has been deprecated. Please use AssemblyFlags instead. http://go.microsoft.com/fwlink/?linkid=14202")]
		[CLSCompliant(false)]
		public uint Flags
		{
			get
			{
				return (uint)this.m_flags;
			}
		}

		// Token: 0x17000A08 RID: 2568
		// (get) Token: 0x0600434A RID: 17226 RVA: 0x000F7A7D File Offset: 0x000F5C7D
		[__DynamicallyInvokable]
		public int AssemblyFlags
		{
			[__DynamicallyInvokable]
			get
			{
				return (int)this.m_flags;
			}
		}

		// Token: 0x0600434B RID: 17227 RVA: 0x000F7A85 File Offset: 0x000F5C85
		[Obsolete("This constructor has been deprecated. Please use AssemblyFlagsAttribute(AssemblyNameFlags) instead. http://go.microsoft.com/fwlink/?linkid=14202")]
		public AssemblyFlagsAttribute(int assemblyFlags)
		{
			this.m_flags = (AssemblyNameFlags)assemblyFlags;
		}

		// Token: 0x0600434C RID: 17228 RVA: 0x000F7A94 File Offset: 0x000F5C94
		[__DynamicallyInvokable]
		public AssemblyFlagsAttribute(AssemblyNameFlags assemblyFlags)
		{
			this.m_flags = assemblyFlags;
		}

		// Token: 0x04001B51 RID: 6993
		private AssemblyNameFlags m_flags;
	}
}
