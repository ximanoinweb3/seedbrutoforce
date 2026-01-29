using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020005E2 RID: 1506
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = false, Inherited = false)]
	[ComVisible(true)]
	public sealed class ObfuscateAssemblyAttribute : Attribute
	{
		// Token: 0x060046C6 RID: 18118 RVA: 0x001012F0 File Offset: 0x000FF4F0
		public ObfuscateAssemblyAttribute(bool assemblyIsPrivate)
		{
			this.m_assemblyIsPrivate = assemblyIsPrivate;
		}

		// Token: 0x17000AF9 RID: 2809
		// (get) Token: 0x060046C7 RID: 18119 RVA: 0x00101306 File Offset: 0x000FF506
		public bool AssemblyIsPrivate
		{
			get
			{
				return this.m_assemblyIsPrivate;
			}
		}

		// Token: 0x17000AFA RID: 2810
		// (get) Token: 0x060046C8 RID: 18120 RVA: 0x0010130E File Offset: 0x000FF50E
		// (set) Token: 0x060046C9 RID: 18121 RVA: 0x00101316 File Offset: 0x000FF516
		public bool StripAfterObfuscation
		{
			get
			{
				return this.m_strip;
			}
			set
			{
				this.m_strip = value;
			}
		}

		// Token: 0x04001D08 RID: 7432
		private bool m_assemblyIsPrivate;

		// Token: 0x04001D09 RID: 7433
		private bool m_strip = true;
	}
}
