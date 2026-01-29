using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x020002B8 RID: 696
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Delegate, AllowMultiple = true, Inherited = false)]
	[ComVisible(true)]
	[Serializable]
	public sealed class HostProtectionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x060024F4 RID: 9460 RVA: 0x00086DBB File Offset: 0x00084FBB
		public HostProtectionAttribute() : base(SecurityAction.LinkDemand)
		{
		}

		// Token: 0x060024F5 RID: 9461 RVA: 0x00086DC4 File Offset: 0x00084FC4
		public HostProtectionAttribute(SecurityAction action) : base(action)
		{
			if (action != SecurityAction.LinkDemand)
			{
				throw new ArgumentException(Environment.GetResourceString("Argument_InvalidFlag"));
			}
		}

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x060024F6 RID: 9462 RVA: 0x00086DE1 File Offset: 0x00084FE1
		// (set) Token: 0x060024F7 RID: 9463 RVA: 0x00086DE9 File Offset: 0x00084FE9
		public HostProtectionResource Resources
		{
			get
			{
				return this.m_resources;
			}
			set
			{
				this.m_resources = value;
			}
		}

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x060024F8 RID: 9464 RVA: 0x00086DF2 File Offset: 0x00084FF2
		// (set) Token: 0x060024F9 RID: 9465 RVA: 0x00086DFF File Offset: 0x00084FFF
		public bool Synchronization
		{
			get
			{
				return (this.m_resources & HostProtectionResource.Synchronization) > HostProtectionResource.None;
			}
			set
			{
				this.m_resources = (value ? (this.m_resources | HostProtectionResource.Synchronization) : (this.m_resources & ~HostProtectionResource.Synchronization));
			}
		}

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x060024FA RID: 9466 RVA: 0x00086E1D File Offset: 0x0008501D
		// (set) Token: 0x060024FB RID: 9467 RVA: 0x00086E2A File Offset: 0x0008502A
		public bool SharedState
		{
			get
			{
				return (this.m_resources & HostProtectionResource.SharedState) > HostProtectionResource.None;
			}
			set
			{
				this.m_resources = (value ? (this.m_resources | HostProtectionResource.SharedState) : (this.m_resources & ~HostProtectionResource.SharedState));
			}
		}

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x060024FC RID: 9468 RVA: 0x00086E48 File Offset: 0x00085048
		// (set) Token: 0x060024FD RID: 9469 RVA: 0x00086E55 File Offset: 0x00085055
		public bool ExternalProcessMgmt
		{
			get
			{
				return (this.m_resources & HostProtectionResource.ExternalProcessMgmt) > HostProtectionResource.None;
			}
			set
			{
				this.m_resources = (value ? (this.m_resources | HostProtectionResource.ExternalProcessMgmt) : (this.m_resources & ~HostProtectionResource.ExternalProcessMgmt));
			}
		}

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x060024FE RID: 9470 RVA: 0x00086E73 File Offset: 0x00085073
		// (set) Token: 0x060024FF RID: 9471 RVA: 0x00086E80 File Offset: 0x00085080
		public bool SelfAffectingProcessMgmt
		{
			get
			{
				return (this.m_resources & HostProtectionResource.SelfAffectingProcessMgmt) > HostProtectionResource.None;
			}
			set
			{
				this.m_resources = (value ? (this.m_resources | HostProtectionResource.SelfAffectingProcessMgmt) : (this.m_resources & ~HostProtectionResource.SelfAffectingProcessMgmt));
			}
		}

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x06002500 RID: 9472 RVA: 0x00086E9E File Offset: 0x0008509E
		// (set) Token: 0x06002501 RID: 9473 RVA: 0x00086EAC File Offset: 0x000850AC
		public bool ExternalThreading
		{
			get
			{
				return (this.m_resources & HostProtectionResource.ExternalThreading) > HostProtectionResource.None;
			}
			set
			{
				this.m_resources = (value ? (this.m_resources | HostProtectionResource.ExternalThreading) : (this.m_resources & ~HostProtectionResource.ExternalThreading));
			}
		}

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x06002502 RID: 9474 RVA: 0x00086ECB File Offset: 0x000850CB
		// (set) Token: 0x06002503 RID: 9475 RVA: 0x00086ED9 File Offset: 0x000850D9
		public bool SelfAffectingThreading
		{
			get
			{
				return (this.m_resources & HostProtectionResource.SelfAffectingThreading) > HostProtectionResource.None;
			}
			set
			{
				this.m_resources = (value ? (this.m_resources | HostProtectionResource.SelfAffectingThreading) : (this.m_resources & ~HostProtectionResource.SelfAffectingThreading));
			}
		}

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x06002504 RID: 9476 RVA: 0x00086EF8 File Offset: 0x000850F8
		// (set) Token: 0x06002505 RID: 9477 RVA: 0x00086F06 File Offset: 0x00085106
		[ComVisible(true)]
		public bool SecurityInfrastructure
		{
			get
			{
				return (this.m_resources & HostProtectionResource.SecurityInfrastructure) > HostProtectionResource.None;
			}
			set
			{
				this.m_resources = (value ? (this.m_resources | HostProtectionResource.SecurityInfrastructure) : (this.m_resources & ~HostProtectionResource.SecurityInfrastructure));
			}
		}

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x06002506 RID: 9478 RVA: 0x00086F25 File Offset: 0x00085125
		// (set) Token: 0x06002507 RID: 9479 RVA: 0x00086F36 File Offset: 0x00085136
		public bool UI
		{
			get
			{
				return (this.m_resources & HostProtectionResource.UI) > HostProtectionResource.None;
			}
			set
			{
				this.m_resources = (value ? (this.m_resources | HostProtectionResource.UI) : (this.m_resources & ~HostProtectionResource.UI));
			}
		}

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x06002508 RID: 9480 RVA: 0x00086F5B File Offset: 0x0008515B
		// (set) Token: 0x06002509 RID: 9481 RVA: 0x00086F6C File Offset: 0x0008516C
		public bool MayLeakOnAbort
		{
			get
			{
				return (this.m_resources & HostProtectionResource.MayLeakOnAbort) > HostProtectionResource.None;
			}
			set
			{
				this.m_resources = (value ? (this.m_resources | HostProtectionResource.MayLeakOnAbort) : (this.m_resources & ~HostProtectionResource.MayLeakOnAbort));
			}
		}

		// Token: 0x0600250A RID: 9482 RVA: 0x00086F91 File Offset: 0x00085191
		public override IPermission CreatePermission()
		{
			if (this.m_unrestricted)
			{
				return new HostProtectionPermission(PermissionState.Unrestricted);
			}
			return new HostProtectionPermission(this.m_resources);
		}

		// Token: 0x04000DE2 RID: 3554
		private HostProtectionResource m_resources;
	}
}
