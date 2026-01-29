using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security;

namespace System.Threading
{
	// Token: 0x020004C5 RID: 1221
	[Serializable]
	internal sealed class DomainCompressedStack
	{
		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x06003AA8 RID: 15016 RVA: 0x000DE35C File Offset: 0x000DC55C
		internal PermissionListSet PLS
		{
			get
			{
				return this.m_pls;
			}
		}

		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x06003AA9 RID: 15017 RVA: 0x000DE364 File Offset: 0x000DC564
		internal bool ConstructionHalted
		{
			get
			{
				return this.m_bHaltConstruction;
			}
		}

		// Token: 0x06003AAA RID: 15018 RVA: 0x000DE36C File Offset: 0x000DC56C
		[SecurityCritical]
		private static DomainCompressedStack CreateManagedObject(IntPtr unmanagedDCS)
		{
			DomainCompressedStack domainCompressedStack = new DomainCompressedStack();
			domainCompressedStack.m_pls = PermissionListSet.CreateCompressedState(unmanagedDCS, out domainCompressedStack.m_bHaltConstruction);
			return domainCompressedStack;
		}

		// Token: 0x06003AAB RID: 15019
		[SecurityCritical]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern int GetDescCount(IntPtr dcs);

		// Token: 0x06003AAC RID: 15020
		[SecurityCritical]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern void GetDomainPermissionSets(IntPtr dcs, out PermissionSet granted, out PermissionSet refused);

		// Token: 0x06003AAD RID: 15021
		[SecurityCritical]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern bool GetDescriptorInfo(IntPtr dcs, int index, out PermissionSet granted, out PermissionSet refused, out Assembly assembly, out FrameSecurityDescriptor fsd);

		// Token: 0x06003AAE RID: 15022
		[SecurityCritical]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern bool IgnoreDomain(IntPtr dcs);

		// Token: 0x040018C2 RID: 6338
		private PermissionListSet m_pls;

		// Token: 0x040018C3 RID: 6339
		private bool m_bHaltConstruction;
	}
}
