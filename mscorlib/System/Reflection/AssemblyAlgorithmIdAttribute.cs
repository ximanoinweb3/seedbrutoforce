using System;
using System.Configuration.Assemblies;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x02000595 RID: 1429
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	[ComVisible(true)]
	public sealed class AssemblyAlgorithmIdAttribute : Attribute
	{
		// Token: 0x06004345 RID: 17221 RVA: 0x000F7A40 File Offset: 0x000F5C40
		public AssemblyAlgorithmIdAttribute(AssemblyHashAlgorithm algorithmId)
		{
			this.m_algId = (uint)algorithmId;
		}

		// Token: 0x06004346 RID: 17222 RVA: 0x000F7A4F File Offset: 0x000F5C4F
		[CLSCompliant(false)]
		public AssemblyAlgorithmIdAttribute(uint algorithmId)
		{
			this.m_algId = algorithmId;
		}

		// Token: 0x17000A06 RID: 2566
		// (get) Token: 0x06004347 RID: 17223 RVA: 0x000F7A5E File Offset: 0x000F5C5E
		[CLSCompliant(false)]
		public uint AlgorithmId
		{
			get
			{
				return this.m_algId;
			}
		}

		// Token: 0x04001B50 RID: 6992
		private uint m_algId;
	}
}
