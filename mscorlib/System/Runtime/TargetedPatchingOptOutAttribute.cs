using System;

namespace System.Runtime
{
	// Token: 0x020006EC RID: 1772
	[AttributeUsage(AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
	public sealed class TargetedPatchingOptOutAttribute : Attribute
	{
		// Token: 0x06005009 RID: 20489 RVA: 0x00119BC2 File Offset: 0x00117DC2
		public TargetedPatchingOptOutAttribute(string reason)
		{
			this.m_reason = reason;
		}

		// Token: 0x17000D43 RID: 3395
		// (get) Token: 0x0600500A RID: 20490 RVA: 0x00119BD1 File Offset: 0x00117DD1
		public string Reason
		{
			get
			{
				return this.m_reason;
			}
		}

		// Token: 0x0600500B RID: 20491 RVA: 0x00119BD9 File Offset: 0x00117DD9
		private TargetedPatchingOptOutAttribute()
		{
		}

		// Token: 0x04002341 RID: 9025
		private string m_reason;
	}
}
