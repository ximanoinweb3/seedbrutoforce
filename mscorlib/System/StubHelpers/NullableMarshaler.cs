using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Security;

namespace System.StubHelpers
{
	// Token: 0x02000575 RID: 1397
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
	internal static class NullableMarshaler
	{
		// Token: 0x060041F8 RID: 16888 RVA: 0x000F55FC File Offset: 0x000F37FC
		[SecurityCritical]
		internal static IntPtr ConvertToNative<T>(ref T? pManaged) where T : struct
		{
			if (pManaged != null)
			{
				object o = IReferenceFactory.CreateIReference(pManaged);
				return Marshal.GetComInterfaceForObject(o, typeof(IReference<!!0>));
			}
			return IntPtr.Zero;
		}

		// Token: 0x060041F9 RID: 16889 RVA: 0x000F5638 File Offset: 0x000F3838
		[SecurityCritical]
		internal static void ConvertToManagedRetVoid<T>(IntPtr pNative, ref T? retObj) where T : struct
		{
			retObj = NullableMarshaler.ConvertToManaged<T>(pNative);
		}

		// Token: 0x060041FA RID: 16890 RVA: 0x000F5648 File Offset: 0x000F3848
		[SecurityCritical]
		internal static T? ConvertToManaged<T>(IntPtr pNative) where T : struct
		{
			if (pNative != IntPtr.Zero)
			{
				object wrapper = InterfaceMarshaler.ConvertToManagedWithoutUnboxing(pNative);
				return (!!0?)CLRIReferenceImpl<!!0>.UnboxHelper(wrapper);
			}
			return null;
		}
	}
}
