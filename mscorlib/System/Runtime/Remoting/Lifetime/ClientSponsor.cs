using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;

namespace System.Runtime.Remoting.Lifetime
{
	// Token: 0x020007F0 RID: 2032
	[SecurityCritical]
	[ComVisible(true)]
	[SecurityPermission(SecurityAction.InheritanceDemand, Flags = SecurityPermissionFlag.Infrastructure)]
	public class ClientSponsor : MarshalByRefObject, ISponsor
	{
		// Token: 0x060057EA RID: 22506 RVA: 0x001351C2 File Offset: 0x001333C2
		public ClientSponsor()
		{
		}

		// Token: 0x060057EB RID: 22507 RVA: 0x001351EB File Offset: 0x001333EB
		public ClientSponsor(TimeSpan renewalTime)
		{
			this.m_renewalTime = renewalTime;
		}

		// Token: 0x17000EAD RID: 3757
		// (get) Token: 0x060057EC RID: 22508 RVA: 0x0013521B File Offset: 0x0013341B
		// (set) Token: 0x060057ED RID: 22509 RVA: 0x00135223 File Offset: 0x00133423
		public TimeSpan RenewalTime
		{
			get
			{
				return this.m_renewalTime;
			}
			set
			{
				this.m_renewalTime = value;
			}
		}

		// Token: 0x060057EE RID: 22510 RVA: 0x0013522C File Offset: 0x0013342C
		[SecurityCritical]
		public bool Register(MarshalByRefObject obj)
		{
			ILease lease = (ILease)obj.GetLifetimeService();
			if (lease == null)
			{
				return false;
			}
			lease.Register(this);
			Hashtable obj2 = this.sponsorTable;
			lock (obj2)
			{
				this.sponsorTable[obj] = lease;
			}
			return true;
		}

		// Token: 0x060057EF RID: 22511 RVA: 0x0013528C File Offset: 0x0013348C
		[SecurityCritical]
		public void Unregister(MarshalByRefObject obj)
		{
			ILease lease = null;
			Hashtable obj2 = this.sponsorTable;
			lock (obj2)
			{
				lease = (ILease)this.sponsorTable[obj];
			}
			if (lease != null)
			{
				lease.Unregister(this);
			}
		}

		// Token: 0x060057F0 RID: 22512 RVA: 0x001352E4 File Offset: 0x001334E4
		[SecurityCritical]
		public TimeSpan Renewal(ILease lease)
		{
			return this.m_renewalTime;
		}

		// Token: 0x060057F1 RID: 22513 RVA: 0x001352EC File Offset: 0x001334EC
		[SecurityCritical]
		public void Close()
		{
			Hashtable obj = this.sponsorTable;
			lock (obj)
			{
				IDictionaryEnumerator enumerator = this.sponsorTable.GetEnumerator();
				while (enumerator.MoveNext())
				{
					((ILease)enumerator.Value).Unregister(this);
				}
				this.sponsorTable.Clear();
			}
		}

		// Token: 0x060057F2 RID: 22514 RVA: 0x00135358 File Offset: 0x00133558
		[SecurityCritical]
		public override object InitializeLifetimeService()
		{
			return null;
		}

		// Token: 0x060057F3 RID: 22515 RVA: 0x0013535C File Offset: 0x0013355C
		[SecuritySafeCritical]
		~ClientSponsor()
		{
		}

		// Token: 0x040027DF RID: 10207
		private Hashtable sponsorTable = new Hashtable(10);

		// Token: 0x040027E0 RID: 10208
		private TimeSpan m_renewalTime = TimeSpan.FromMinutes(2.0);
	}
}
