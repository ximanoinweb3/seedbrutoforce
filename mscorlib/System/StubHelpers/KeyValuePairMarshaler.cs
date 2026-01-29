using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Security;

namespace System.StubHelpers
{
	// Token: 0x0200057B RID: 1403
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
	internal static class KeyValuePairMarshaler
	{
		// Token: 0x06004202 RID: 16898 RVA: 0x000F5834 File Offset: 0x000F3A34
		[SecurityCritical]
		internal static IntPtr ConvertToNative<K, V>([In] ref KeyValuePair<K, V> pair)
		{
			IKeyValuePair<K, V> o = new CLRIKeyValuePairImpl<!!0, !!1>(ref pair);
			return Marshal.GetComInterfaceForObject(o, typeof(IKeyValuePair<!!0, !!1>));
		}

		// Token: 0x06004203 RID: 16899 RVA: 0x000F5858 File Offset: 0x000F3A58
		[SecurityCritical]
		internal static KeyValuePair<K, V> ConvertToManaged<K, V>(IntPtr pInsp)
		{
			object obj = InterfaceMarshaler.ConvertToManagedWithoutUnboxing(pInsp);
			IKeyValuePair<K, V> keyValuePair = (IKeyValuePair<!!0, !!1>)obj;
			return new KeyValuePair<!!0, !!1>(keyValuePair.Key, keyValuePair.Value);
		}

		// Token: 0x06004204 RID: 16900 RVA: 0x000F5884 File Offset: 0x000F3A84
		[SecurityCritical]
		internal static object ConvertToManagedBox<K, V>(IntPtr pInsp)
		{
			return KeyValuePairMarshaler.ConvertToManaged<K, V>(pInsp);
		}
	}
}
