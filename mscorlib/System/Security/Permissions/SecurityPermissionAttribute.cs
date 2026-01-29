using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x020002CB RID: 715
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[ComVisible(true)]
	[Serializable]
	public sealed class SecurityPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x0600258D RID: 9613 RVA: 0x00087FC9 File Offset: 0x000861C9
		public SecurityPermissionAttribute(SecurityAction action) : base(action)
		{
		}

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x0600258E RID: 9614 RVA: 0x00087FD2 File Offset: 0x000861D2
		// (set) Token: 0x0600258F RID: 9615 RVA: 0x00087FDA File Offset: 0x000861DA
		public SecurityPermissionFlag Flags
		{
			get
			{
				return this.m_flag;
			}
			set
			{
				this.m_flag = value;
			}
		}

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06002590 RID: 9616 RVA: 0x00087FE3 File Offset: 0x000861E3
		// (set) Token: 0x06002591 RID: 9617 RVA: 0x00087FF0 File Offset: 0x000861F0
		public bool Assertion
		{
			get
			{
				return (this.m_flag & SecurityPermissionFlag.Assertion) > SecurityPermissionFlag.NoFlags;
			}
			set
			{
				this.m_flag = (value ? (this.m_flag | SecurityPermissionFlag.Assertion) : (this.m_flag & ~SecurityPermissionFlag.Assertion));
			}
		}

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06002592 RID: 9618 RVA: 0x0008800E File Offset: 0x0008620E
		// (set) Token: 0x06002593 RID: 9619 RVA: 0x0008801B File Offset: 0x0008621B
		public bool UnmanagedCode
		{
			get
			{
				return (this.m_flag & SecurityPermissionFlag.UnmanagedCode) > SecurityPermissionFlag.NoFlags;
			}
			set
			{
				this.m_flag = (value ? (this.m_flag | SecurityPermissionFlag.UnmanagedCode) : (this.m_flag & ~SecurityPermissionFlag.UnmanagedCode));
			}
		}

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06002594 RID: 9620 RVA: 0x00088039 File Offset: 0x00086239
		// (set) Token: 0x06002595 RID: 9621 RVA: 0x00088046 File Offset: 0x00086246
		public bool SkipVerification
		{
			get
			{
				return (this.m_flag & SecurityPermissionFlag.SkipVerification) > SecurityPermissionFlag.NoFlags;
			}
			set
			{
				this.m_flag = (value ? (this.m_flag | SecurityPermissionFlag.SkipVerification) : (this.m_flag & ~SecurityPermissionFlag.SkipVerification));
			}
		}

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x06002596 RID: 9622 RVA: 0x00088064 File Offset: 0x00086264
		// (set) Token: 0x06002597 RID: 9623 RVA: 0x00088071 File Offset: 0x00086271
		public bool Execution
		{
			get
			{
				return (this.m_flag & SecurityPermissionFlag.Execution) > SecurityPermissionFlag.NoFlags;
			}
			set
			{
				this.m_flag = (value ? (this.m_flag | SecurityPermissionFlag.Execution) : (this.m_flag & ~SecurityPermissionFlag.Execution));
			}
		}

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x06002598 RID: 9624 RVA: 0x0008808F File Offset: 0x0008628F
		// (set) Token: 0x06002599 RID: 9625 RVA: 0x0008809D File Offset: 0x0008629D
		public bool ControlThread
		{
			get
			{
				return (this.m_flag & SecurityPermissionFlag.ControlThread) > SecurityPermissionFlag.NoFlags;
			}
			set
			{
				this.m_flag = (value ? (this.m_flag | SecurityPermissionFlag.ControlThread) : (this.m_flag & ~SecurityPermissionFlag.ControlThread));
			}
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x0600259A RID: 9626 RVA: 0x000880BC File Offset: 0x000862BC
		// (set) Token: 0x0600259B RID: 9627 RVA: 0x000880CA File Offset: 0x000862CA
		public bool ControlEvidence
		{
			get
			{
				return (this.m_flag & SecurityPermissionFlag.ControlEvidence) > SecurityPermissionFlag.NoFlags;
			}
			set
			{
				this.m_flag = (value ? (this.m_flag | SecurityPermissionFlag.ControlEvidence) : (this.m_flag & ~SecurityPermissionFlag.ControlEvidence));
			}
		}

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x0600259C RID: 9628 RVA: 0x000880E9 File Offset: 0x000862E9
		// (set) Token: 0x0600259D RID: 9629 RVA: 0x000880F7 File Offset: 0x000862F7
		public bool ControlPolicy
		{
			get
			{
				return (this.m_flag & SecurityPermissionFlag.ControlPolicy) > SecurityPermissionFlag.NoFlags;
			}
			set
			{
				this.m_flag = (value ? (this.m_flag | SecurityPermissionFlag.ControlPolicy) : (this.m_flag & ~SecurityPermissionFlag.ControlPolicy));
			}
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x0600259E RID: 9630 RVA: 0x00088116 File Offset: 0x00086316
		// (set) Token: 0x0600259F RID: 9631 RVA: 0x00088127 File Offset: 0x00086327
		public bool SerializationFormatter
		{
			get
			{
				return (this.m_flag & SecurityPermissionFlag.SerializationFormatter) > SecurityPermissionFlag.NoFlags;
			}
			set
			{
				this.m_flag = (value ? (this.m_flag | SecurityPermissionFlag.SerializationFormatter) : (this.m_flag & ~SecurityPermissionFlag.SerializationFormatter));
			}
		}

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x060025A0 RID: 9632 RVA: 0x0008814C File Offset: 0x0008634C
		// (set) Token: 0x060025A1 RID: 9633 RVA: 0x0008815D File Offset: 0x0008635D
		public bool ControlDomainPolicy
		{
			get
			{
				return (this.m_flag & SecurityPermissionFlag.ControlDomainPolicy) > SecurityPermissionFlag.NoFlags;
			}
			set
			{
				this.m_flag = (value ? (this.m_flag | SecurityPermissionFlag.ControlDomainPolicy) : (this.m_flag & ~SecurityPermissionFlag.ControlDomainPolicy));
			}
		}

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x060025A2 RID: 9634 RVA: 0x00088182 File Offset: 0x00086382
		// (set) Token: 0x060025A3 RID: 9635 RVA: 0x00088193 File Offset: 0x00086393
		public bool ControlPrincipal
		{
			get
			{
				return (this.m_flag & SecurityPermissionFlag.ControlPrincipal) > SecurityPermissionFlag.NoFlags;
			}
			set
			{
				this.m_flag = (value ? (this.m_flag | SecurityPermissionFlag.ControlPrincipal) : (this.m_flag & ~SecurityPermissionFlag.ControlPrincipal));
			}
		}

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x060025A4 RID: 9636 RVA: 0x000881B8 File Offset: 0x000863B8
		// (set) Token: 0x060025A5 RID: 9637 RVA: 0x000881C9 File Offset: 0x000863C9
		public bool ControlAppDomain
		{
			get
			{
				return (this.m_flag & SecurityPermissionFlag.ControlAppDomain) > SecurityPermissionFlag.NoFlags;
			}
			set
			{
				this.m_flag = (value ? (this.m_flag | SecurityPermissionFlag.ControlAppDomain) : (this.m_flag & ~SecurityPermissionFlag.ControlAppDomain));
			}
		}

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x060025A6 RID: 9638 RVA: 0x000881EE File Offset: 0x000863EE
		// (set) Token: 0x060025A7 RID: 9639 RVA: 0x000881FF File Offset: 0x000863FF
		public bool RemotingConfiguration
		{
			get
			{
				return (this.m_flag & SecurityPermissionFlag.RemotingConfiguration) > SecurityPermissionFlag.NoFlags;
			}
			set
			{
				this.m_flag = (value ? (this.m_flag | SecurityPermissionFlag.RemotingConfiguration) : (this.m_flag & ~SecurityPermissionFlag.RemotingConfiguration));
			}
		}

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x060025A8 RID: 9640 RVA: 0x00088224 File Offset: 0x00086424
		// (set) Token: 0x060025A9 RID: 9641 RVA: 0x00088235 File Offset: 0x00086435
		[ComVisible(true)]
		public bool Infrastructure
		{
			get
			{
				return (this.m_flag & SecurityPermissionFlag.Infrastructure) > SecurityPermissionFlag.NoFlags;
			}
			set
			{
				this.m_flag = (value ? (this.m_flag | SecurityPermissionFlag.Infrastructure) : (this.m_flag & ~SecurityPermissionFlag.Infrastructure));
			}
		}

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x060025AA RID: 9642 RVA: 0x0008825A File Offset: 0x0008645A
		// (set) Token: 0x060025AB RID: 9643 RVA: 0x0008826B File Offset: 0x0008646B
		public bool BindingRedirects
		{
			get
			{
				return (this.m_flag & SecurityPermissionFlag.BindingRedirects) > SecurityPermissionFlag.NoFlags;
			}
			set
			{
				this.m_flag = (value ? (this.m_flag | SecurityPermissionFlag.BindingRedirects) : (this.m_flag & ~SecurityPermissionFlag.BindingRedirects));
			}
		}

		// Token: 0x060025AC RID: 9644 RVA: 0x00088290 File Offset: 0x00086490
		public override IPermission CreatePermission()
		{
			if (this.m_unrestricted)
			{
				return new SecurityPermission(PermissionState.Unrestricted);
			}
			return new SecurityPermission(this.m_flag);
		}

		// Token: 0x04000E47 RID: 3655
		private SecurityPermissionFlag m_flag;
	}
}
