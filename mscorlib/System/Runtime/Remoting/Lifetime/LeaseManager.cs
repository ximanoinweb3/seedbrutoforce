using System;
using System.Collections;
using System.Diagnostics;
using System.Security;
using System.Threading;

namespace System.Runtime.Remoting.Lifetime
{
	// Token: 0x020007F5 RID: 2037
	internal class LeaseManager
	{
		// Token: 0x06005821 RID: 22561 RVA: 0x00135CF0 File Offset: 0x00133EF0
		internal static bool IsInitialized()
		{
			DomainSpecificRemotingData remotingData = Thread.GetDomain().RemotingData;
			LeaseManager leaseManager = remotingData.LeaseManager;
			return leaseManager != null;
		}

		// Token: 0x06005822 RID: 22562 RVA: 0x00135D14 File Offset: 0x00133F14
		[SecurityCritical]
		internal static LeaseManager GetLeaseManager(TimeSpan pollTime)
		{
			DomainSpecificRemotingData remotingData = Thread.GetDomain().RemotingData;
			LeaseManager leaseManager = remotingData.LeaseManager;
			if (leaseManager == null)
			{
				DomainSpecificRemotingData obj = remotingData;
				lock (obj)
				{
					if (remotingData.LeaseManager == null)
					{
						remotingData.LeaseManager = new LeaseManager(pollTime);
					}
					leaseManager = remotingData.LeaseManager;
				}
			}
			return leaseManager;
		}

		// Token: 0x06005823 RID: 22563 RVA: 0x00135D7C File Offset: 0x00133F7C
		internal static LeaseManager GetLeaseManager()
		{
			DomainSpecificRemotingData remotingData = Thread.GetDomain().RemotingData;
			return remotingData.LeaseManager;
		}

		// Token: 0x06005824 RID: 22564 RVA: 0x00135D9C File Offset: 0x00133F9C
		[SecurityCritical]
		private LeaseManager(TimeSpan pollTime)
		{
			this.pollTime = pollTime;
			this.leaseTimeAnalyzerDelegate = new TimerCallback(this.LeaseTimeAnalyzer);
			this.waitHandle = new AutoResetEvent(false);
			this.leaseTimer = new Timer(this.leaseTimeAnalyzerDelegate, null, -1, -1);
			this.leaseTimer.Change((int)pollTime.TotalMilliseconds, -1);
		}

		// Token: 0x06005825 RID: 22565 RVA: 0x00135E24 File Offset: 0x00134024
		internal void ChangePollTime(TimeSpan pollTime)
		{
			this.pollTime = pollTime;
		}

		// Token: 0x06005826 RID: 22566 RVA: 0x00135E30 File Offset: 0x00134030
		internal void ActivateLease(Lease lease)
		{
			Hashtable obj = this.leaseToTimeTable;
			lock (obj)
			{
				this.leaseToTimeTable[lease] = lease.leaseTime;
			}
		}

		// Token: 0x06005827 RID: 22567 RVA: 0x00135E84 File Offset: 0x00134084
		internal void DeleteLease(Lease lease)
		{
			Hashtable obj = this.leaseToTimeTable;
			lock (obj)
			{
				this.leaseToTimeTable.Remove(lease);
			}
		}

		// Token: 0x06005828 RID: 22568 RVA: 0x00135ECC File Offset: 0x001340CC
		[Conditional("_LOGGING")]
		internal void DumpLeases(Lease[] leases)
		{
			for (int i = 0; i < leases.Length; i++)
			{
			}
		}

		// Token: 0x06005829 RID: 22569 RVA: 0x00135EE8 File Offset: 0x001340E8
		internal ILease GetLease(MarshalByRefObject obj)
		{
			bool flag = true;
			Identity identity = MarshalByRefObject.GetIdentity(obj, out flag);
			if (identity == null)
			{
				return null;
			}
			return identity.Lease;
		}

		// Token: 0x0600582A RID: 22570 RVA: 0x00135F0C File Offset: 0x0013410C
		internal void ChangedLeaseTime(Lease lease, DateTime newTime)
		{
			Hashtable obj = this.leaseToTimeTable;
			lock (obj)
			{
				this.leaseToTimeTable[lease] = newTime;
			}
		}

		// Token: 0x0600582B RID: 22571 RVA: 0x00135F58 File Offset: 0x00134158
		internal void RegisterSponsorCall(Lease lease, object sponsorId, TimeSpan sponsorshipTimeOut)
		{
			Hashtable obj = this.sponsorTable;
			lock (obj)
			{
				DateTime sponsorWaitTime = DateTime.UtcNow.Add(sponsorshipTimeOut);
				this.sponsorTable[sponsorId] = new LeaseManager.SponsorInfo(lease, sponsorId, sponsorWaitTime);
			}
		}

		// Token: 0x0600582C RID: 22572 RVA: 0x00135FB8 File Offset: 0x001341B8
		internal void DeleteSponsor(object sponsorId)
		{
			Hashtable obj = this.sponsorTable;
			lock (obj)
			{
				this.sponsorTable.Remove(sponsorId);
			}
		}

		// Token: 0x0600582D RID: 22573 RVA: 0x00136000 File Offset: 0x00134200
		[SecurityCritical]
		private void LeaseTimeAnalyzer(object state)
		{
			DateTime utcNow = DateTime.UtcNow;
			Hashtable obj = this.leaseToTimeTable;
			lock (obj)
			{
				IDictionaryEnumerator enumerator = this.leaseToTimeTable.GetEnumerator();
				while (enumerator.MoveNext())
				{
					DateTime dateTime = (DateTime)enumerator.Value;
					Lease value = (Lease)enumerator.Key;
					if (dateTime.CompareTo(utcNow) < 0)
					{
						this.tempObjects.Add(value);
					}
				}
				for (int i = 0; i < this.tempObjects.Count; i++)
				{
					Lease key = (Lease)this.tempObjects[i];
					this.leaseToTimeTable.Remove(key);
				}
			}
			for (int j = 0; j < this.tempObjects.Count; j++)
			{
				Lease lease = (Lease)this.tempObjects[j];
				if (lease != null)
				{
					lease.LeaseExpired(utcNow);
				}
			}
			this.tempObjects.Clear();
			Hashtable obj2 = this.sponsorTable;
			lock (obj2)
			{
				IDictionaryEnumerator enumerator2 = this.sponsorTable.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					object key2 = enumerator2.Key;
					LeaseManager.SponsorInfo sponsorInfo = (LeaseManager.SponsorInfo)enumerator2.Value;
					if (sponsorInfo.sponsorWaitTime.CompareTo(utcNow) < 0)
					{
						this.tempObjects.Add(sponsorInfo);
					}
				}
				for (int k = 0; k < this.tempObjects.Count; k++)
				{
					LeaseManager.SponsorInfo sponsorInfo2 = (LeaseManager.SponsorInfo)this.tempObjects[k];
					this.sponsorTable.Remove(sponsorInfo2.sponsorId);
				}
			}
			for (int l = 0; l < this.tempObjects.Count; l++)
			{
				LeaseManager.SponsorInfo sponsorInfo3 = (LeaseManager.SponsorInfo)this.tempObjects[l];
				if (sponsorInfo3 != null && sponsorInfo3.lease != null)
				{
					sponsorInfo3.lease.SponsorTimeout(sponsorInfo3.sponsorId);
					this.tempObjects[l] = null;
				}
			}
			this.tempObjects.Clear();
			this.leaseTimer.Change((int)this.pollTime.TotalMilliseconds, -1);
		}

		// Token: 0x040027EE RID: 10222
		private Hashtable leaseToTimeTable = new Hashtable();

		// Token: 0x040027EF RID: 10223
		private Hashtable sponsorTable = new Hashtable();

		// Token: 0x040027F0 RID: 10224
		private TimeSpan pollTime;

		// Token: 0x040027F1 RID: 10225
		private AutoResetEvent waitHandle;

		// Token: 0x040027F2 RID: 10226
		private TimerCallback leaseTimeAnalyzerDelegate;

		// Token: 0x040027F3 RID: 10227
		private volatile Timer leaseTimer;

		// Token: 0x040027F4 RID: 10228
		private ArrayList tempObjects = new ArrayList(10);

		// Token: 0x02000C3E RID: 3134
		internal class SponsorInfo
		{
			// Token: 0x06006F7B RID: 28539 RVA: 0x0017FCE2 File Offset: 0x0017DEE2
			internal SponsorInfo(Lease lease, object sponsorId, DateTime sponsorWaitTime)
			{
				this.lease = lease;
				this.sponsorId = sponsorId;
				this.sponsorWaitTime = sponsorWaitTime;
			}

			// Token: 0x04003709 RID: 14089
			internal Lease lease;

			// Token: 0x0400370A RID: 14090
			internal object sponsorId;

			// Token: 0x0400370B RID: 14091
			internal DateTime sponsorWaitTime;
		}
	}
}
