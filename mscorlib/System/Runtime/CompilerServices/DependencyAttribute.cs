using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000898 RID: 2200
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
	[Serializable]
	public sealed class DependencyAttribute : Attribute
	{
		// Token: 0x06005C96 RID: 23702 RVA: 0x00144DEA File Offset: 0x00142FEA
		public DependencyAttribute(string dependentAssemblyArgument, LoadHint loadHintArgument)
		{
			this.dependentAssembly = dependentAssemblyArgument;
			this.loadHint = loadHintArgument;
		}

		// Token: 0x17001004 RID: 4100
		// (get) Token: 0x06005C97 RID: 23703 RVA: 0x00144E00 File Offset: 0x00143000
		public string DependentAssembly
		{
			get
			{
				return this.dependentAssembly;
			}
		}

		// Token: 0x17001005 RID: 4101
		// (get) Token: 0x06005C98 RID: 23704 RVA: 0x00144E08 File Offset: 0x00143008
		public LoadHint LoadHint
		{
			get
			{
				return this.loadHint;
			}
		}

		// Token: 0x04002976 RID: 10614
		private string dependentAssembly;

		// Token: 0x04002977 RID: 10615
		private LoadHint loadHint;
	}
}
