using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Remoting.Lifetime
{
	// Token: 0x020007F1 RID: 2033
	[ComVisible(true)]
	public interface ILease
	{
		// Token: 0x060057F4 RID: 22516
		[SecurityCritical]
		void Register(ISponsor obj, TimeSpan renewalTime);

		// Token: 0x060057F5 RID: 22517
		[SecurityCritical]
		void Register(ISponsor obj);

		// Token: 0x060057F6 RID: 22518
		[SecurityCritical]
		void Unregister(ISponsor obj);

		// Token: 0x060057F7 RID: 22519
		[SecurityCritical]
		TimeSpan Renew(TimeSpan renewalTime);

		// Token: 0x17000EAE RID: 3758
		// (get) Token: 0x060057F8 RID: 22520
		// (set) Token: 0x060057F9 RID: 22521
		TimeSpan RenewOnCallTime { [SecurityCritical] get; [SecurityCritical] set; }

		// Token: 0x17000EAF RID: 3759
		// (get) Token: 0x060057FA RID: 22522
		// (set) Token: 0x060057FB RID: 22523
		TimeSpan SponsorshipTimeout { [SecurityCritical] get; [SecurityCritical] set; }

		// Token: 0x17000EB0 RID: 3760
		// (get) Token: 0x060057FC RID: 22524
		// (set) Token: 0x060057FD RID: 22525
		TimeSpan InitialLeaseTime { [SecurityCritical] get; [SecurityCritical] set; }

		// Token: 0x17000EB1 RID: 3761
		// (get) Token: 0x060057FE RID: 22526
		TimeSpan CurrentLeaseTime { [SecurityCritical] get; }

		// Token: 0x17000EB2 RID: 3762
		// (get) Token: 0x060057FF RID: 22527
		LeaseState CurrentState { [SecurityCritical] get; }
	}
}
