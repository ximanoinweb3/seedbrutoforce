using System;
using System.Runtime.InteropServices;

namespace System.Deployment.Internal.Isolation
{
	// Token: 0x0200067D RID: 1661
	internal struct StoreOperationScavenge
	{
		// Token: 0x06004EB6 RID: 20150 RVA: 0x00118218 File Offset: 0x00116418
		public StoreOperationScavenge(bool Light, ulong SizeLimit, ulong RunLimit, uint ComponentLimit)
		{
			this.Size = (uint)Marshal.SizeOf(typeof(StoreOperationScavenge));
			this.Flags = StoreOperationScavenge.OpFlags.Nothing;
			if (Light)
			{
				this.Flags |= StoreOperationScavenge.OpFlags.Light;
			}
			this.SizeReclaimationLimit = SizeLimit;
			if (SizeLimit != 0UL)
			{
				this.Flags |= StoreOperationScavenge.OpFlags.LimitSize;
			}
			this.RuntimeLimit = RunLimit;
			if (RunLimit != 0UL)
			{
				this.Flags |= StoreOperationScavenge.OpFlags.LimitTime;
			}
			this.ComponentCountLimit = ComponentLimit;
			if (ComponentLimit != 0U)
			{
				this.Flags |= StoreOperationScavenge.OpFlags.LimitCount;
			}
		}

		// Token: 0x06004EB7 RID: 20151 RVA: 0x0011829C File Offset: 0x0011649C
		public StoreOperationScavenge(bool Light)
		{
			this = new StoreOperationScavenge(Light, 0UL, 0UL, 0U);
		}

		// Token: 0x06004EB8 RID: 20152 RVA: 0x001182AA File Offset: 0x001164AA
		public void Destroy()
		{
		}

		// Token: 0x04002199 RID: 8601
		[MarshalAs(UnmanagedType.U4)]
		public uint Size;

		// Token: 0x0400219A RID: 8602
		[MarshalAs(UnmanagedType.U4)]
		public StoreOperationScavenge.OpFlags Flags;

		// Token: 0x0400219B RID: 8603
		[MarshalAs(UnmanagedType.U8)]
		public ulong SizeReclaimationLimit;

		// Token: 0x0400219C RID: 8604
		[MarshalAs(UnmanagedType.U8)]
		public ulong RuntimeLimit;

		// Token: 0x0400219D RID: 8605
		[MarshalAs(UnmanagedType.U4)]
		public uint ComponentCountLimit;

		// Token: 0x02000C1C RID: 3100
		[Flags]
		public enum OpFlags
		{
			// Token: 0x04003698 RID: 13976
			Nothing = 0,
			// Token: 0x04003699 RID: 13977
			Light = 1,
			// Token: 0x0400369A RID: 13978
			LimitSize = 2,
			// Token: 0x0400369B RID: 13979
			LimitTime = 4,
			// Token: 0x0400369C RID: 13980
			LimitCount = 8
		}
	}
}
