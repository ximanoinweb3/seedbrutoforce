using System;

namespace System.Runtime.ConstrainedExecution
{
	// Token: 0x020006FF RID: 1791
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Interface, Inherited = false)]
	public sealed class ReliabilityContractAttribute : Attribute
	{
		// Token: 0x0600504B RID: 20555 RVA: 0x0011A6C4 File Offset: 0x001188C4
		public ReliabilityContractAttribute(Consistency consistencyGuarantee, Cer cer)
		{
			this._consistency = consistencyGuarantee;
			this._cer = cer;
		}

		// Token: 0x17000D58 RID: 3416
		// (get) Token: 0x0600504C RID: 20556 RVA: 0x0011A6DA File Offset: 0x001188DA
		public Consistency ConsistencyGuarantee
		{
			get
			{
				return this._consistency;
			}
		}

		// Token: 0x17000D59 RID: 3417
		// (get) Token: 0x0600504D RID: 20557 RVA: 0x0011A6E2 File Offset: 0x001188E2
		public Cer Cer
		{
			get
			{
				return this._cer;
			}
		}

		// Token: 0x0400237D RID: 9085
		private Consistency _consistency;

		// Token: 0x0400237E RID: 9086
		private Cer _cer;
	}
}
