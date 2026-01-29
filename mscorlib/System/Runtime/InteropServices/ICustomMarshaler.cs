using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200091E RID: 2334
	[ComVisible(true)]
	public interface ICustomMarshaler
	{
		// Token: 0x06005F82 RID: 24450
		object MarshalNativeToManaged(IntPtr pNativeData);

		// Token: 0x06005F83 RID: 24451
		IntPtr MarshalManagedToNative(object ManagedObj);

		// Token: 0x06005F84 RID: 24452
		void CleanUpNativeData(IntPtr pNativeData);

		// Token: 0x06005F85 RID: 24453
		void CleanUpManagedData(object ManagedObj);

		// Token: 0x06005F86 RID: 24454
		int GetNativeDataSize();
	}
}
