using System;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009E3 RID: 2531
	[Guid("30DA92C0-23E8-42A0-AE7C-734A0E5D2782")]
	[ComImport]
	internal interface ICustomProperty
	{
		// Token: 0x1700115C RID: 4444
		// (get) Token: 0x0600647D RID: 25725
		Type Type { get; }

		// Token: 0x1700115D RID: 4445
		// (get) Token: 0x0600647E RID: 25726
		string Name { get; }

		// Token: 0x0600647F RID: 25727
		object GetValue(object target);

		// Token: 0x06006480 RID: 25728
		void SetValue(object target, object value);

		// Token: 0x06006481 RID: 25729
		object GetValue(object target, object indexValue);

		// Token: 0x06006482 RID: 25730
		void SetValue(object target, object value, object indexValue);

		// Token: 0x1700115E RID: 4446
		// (get) Token: 0x06006483 RID: 25731
		bool CanWrite { get; }

		// Token: 0x1700115F RID: 4447
		// (get) Token: 0x06006484 RID: 25732
		bool CanRead { get; }
	}
}
