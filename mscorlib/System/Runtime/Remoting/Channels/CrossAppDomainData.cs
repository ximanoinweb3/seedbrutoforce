using System;
using System.Runtime.ConstrainedExecution;
using System.Security;
using System.Threading;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x0200080A RID: 2058
	[Serializable]
	internal class CrossAppDomainData
	{
		// Token: 0x17000ED2 RID: 3794
		// (get) Token: 0x060058B8 RID: 22712 RVA: 0x00138286 File Offset: 0x00136486
		internal virtual IntPtr ContextID
		{
			get
			{
				return new IntPtr((long)this._ContextID);
			}
		}

		// Token: 0x17000ED3 RID: 3795
		// (get) Token: 0x060058B9 RID: 22713 RVA: 0x00138298 File Offset: 0x00136498
		internal virtual int DomainID
		{
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
			get
			{
				return this._DomainID;
			}
		}

		// Token: 0x17000ED4 RID: 3796
		// (get) Token: 0x060058BA RID: 22714 RVA: 0x001382A0 File Offset: 0x001364A0
		internal virtual string ProcessGuid
		{
			get
			{
				return this._processGuid;
			}
		}

		// Token: 0x060058BB RID: 22715 RVA: 0x001382A8 File Offset: 0x001364A8
		internal CrossAppDomainData(IntPtr ctxId, int domainID, string processGuid)
		{
			this._DomainID = domainID;
			this._processGuid = processGuid;
			this._ContextID = ctxId.ToInt64();
		}

		// Token: 0x060058BC RID: 22716 RVA: 0x001382DC File Offset: 0x001364DC
		internal bool IsFromThisProcess()
		{
			return Identity.ProcessGuid.Equals(this._processGuid);
		}

		// Token: 0x060058BD RID: 22717 RVA: 0x001382EE File Offset: 0x001364EE
		[SecurityCritical]
		internal bool IsFromThisAppDomain()
		{
			return this.IsFromThisProcess() && Thread.GetDomain().GetId() == this._DomainID;
		}

		// Token: 0x0400282E RID: 10286
		private object _ContextID = 0;

		// Token: 0x0400282F RID: 10287
		private int _DomainID;

		// Token: 0x04002830 RID: 10288
		private string _processGuid;
	}
}
