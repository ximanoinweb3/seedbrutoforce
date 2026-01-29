using System;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009EA RID: 2538
	[Guid("6a79e863-4300-459a-9966-cbb660963ee1")]
	[ComImport]
	internal interface IIterator<T>
	{
		// Token: 0x17001164 RID: 4452
		// (get) Token: 0x0600649A RID: 25754
		T Current { get; }

		// Token: 0x17001165 RID: 4453
		// (get) Token: 0x0600649B RID: 25755
		bool HasCurrent { get; }

		// Token: 0x0600649C RID: 25756
		bool MoveNext();

		// Token: 0x0600649D RID: 25757
		int GetMany([Out] T[] items);
	}
}
