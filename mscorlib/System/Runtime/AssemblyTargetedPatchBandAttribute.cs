using System;

namespace System.Runtime
{
	// Token: 0x020006EB RID: 1771
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	public sealed class AssemblyTargetedPatchBandAttribute : Attribute
	{
		// Token: 0x06005007 RID: 20487 RVA: 0x00119BAB File Offset: 0x00117DAB
		public AssemblyTargetedPatchBandAttribute(string targetedPatchBand)
		{
			this.m_targetedPatchBand = targetedPatchBand;
		}

		// Token: 0x17000D42 RID: 3394
		// (get) Token: 0x06005008 RID: 20488 RVA: 0x00119BBA File Offset: 0x00117DBA
		public string TargetedPatchBand
		{
			get
			{
				return this.m_targetedPatchBand;
			}
		}

		// Token: 0x04002340 RID: 9024
		private string m_targetedPatchBand;
	}
}
