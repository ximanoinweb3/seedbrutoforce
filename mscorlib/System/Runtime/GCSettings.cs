using System;
using System.Runtime.ConstrainedExecution;
using System.Security;
using System.Security.Permissions;

namespace System.Runtime
{
	// Token: 0x020006EA RID: 1770
	[__DynamicallyInvokable]
	public static class GCSettings
	{
		// Token: 0x17000D3F RID: 3391
		// (get) Token: 0x06005002 RID: 20482 RVA: 0x00119B48 File Offset: 0x00117D48
		// (set) Token: 0x06005003 RID: 20483 RVA: 0x00119B4F File Offset: 0x00117D4F
		[__DynamicallyInvokable]
		public static GCLatencyMode LatencyMode
		{
			[SecuritySafeCritical]
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
			[__DynamicallyInvokable]
			get
			{
				return (GCLatencyMode)GC.GetGCLatencyMode();
			}
			[SecurityCritical]
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
			[__DynamicallyInvokable]
			[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
			set
			{
				if (value < GCLatencyMode.Batch || value > GCLatencyMode.SustainedLowLatency)
				{
					throw new ArgumentOutOfRangeException(Environment.GetResourceString("ArgumentOutOfRange_Enum"));
				}
				if (GC.SetGCLatencyMode((int)value) == 1)
				{
					throw new InvalidOperationException("The NoGCRegion mode is in progress. End it and then set a different mode.");
				}
			}
		}

		// Token: 0x17000D40 RID: 3392
		// (get) Token: 0x06005004 RID: 20484 RVA: 0x00119B7D File Offset: 0x00117D7D
		// (set) Token: 0x06005005 RID: 20485 RVA: 0x00119B84 File Offset: 0x00117D84
		[__DynamicallyInvokable]
		public static GCLargeObjectHeapCompactionMode LargeObjectHeapCompactionMode
		{
			[SecuritySafeCritical]
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
			[__DynamicallyInvokable]
			get
			{
				return (GCLargeObjectHeapCompactionMode)GC.GetLOHCompactionMode();
			}
			[SecurityCritical]
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
			[__DynamicallyInvokable]
			[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
			set
			{
				if (value < GCLargeObjectHeapCompactionMode.Default || value > GCLargeObjectHeapCompactionMode.CompactOnce)
				{
					throw new ArgumentOutOfRangeException(Environment.GetResourceString("ArgumentOutOfRange_Enum"));
				}
				GC.SetLOHCompactionMode((int)value);
			}
		}

		// Token: 0x17000D41 RID: 3393
		// (get) Token: 0x06005006 RID: 20486 RVA: 0x00119BA4 File Offset: 0x00117DA4
		[__DynamicallyInvokable]
		public static bool IsServerGC
		{
			[SecuritySafeCritical]
			[__DynamicallyInvokable]
			get
			{
				return GC.IsServerGC();
			}
		}

		// Token: 0x02000C2B RID: 3115
		private enum SetLatencyModeStatus
		{
			// Token: 0x040036C9 RID: 14025
			Succeeded,
			// Token: 0x040036CA RID: 14026
			NoGCInProgress
		}
	}
}
