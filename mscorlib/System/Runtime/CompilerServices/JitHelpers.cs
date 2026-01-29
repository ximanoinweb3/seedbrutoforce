using System;
using System.Security;
using System.Threading;

namespace System.Runtime.CompilerServices
{
	// Token: 0x020008AA RID: 2218
	[FriendAccessAllowed]
	internal static class JitHelpers
	{
		// Token: 0x06005C9F RID: 23711 RVA: 0x00144E58 File Offset: 0x00143058
		[SecurityCritical]
		internal static StringHandleOnStack GetStringHandleOnStack(ref string s)
		{
			return new StringHandleOnStack(JitHelpers.UnsafeCastToStackPointer<string>(ref s));
		}

		// Token: 0x06005CA0 RID: 23712 RVA: 0x00144E65 File Offset: 0x00143065
		[SecurityCritical]
		internal static ObjectHandleOnStack GetObjectHandleOnStack<T>(ref T o) where T : class
		{
			return new ObjectHandleOnStack(JitHelpers.UnsafeCastToStackPointer<T>(ref o));
		}

		// Token: 0x06005CA1 RID: 23713 RVA: 0x00144E72 File Offset: 0x00143072
		[SecurityCritical]
		internal static StackCrawlMarkHandle GetStackCrawlMarkHandle(ref StackCrawlMark stackMark)
		{
			return new StackCrawlMarkHandle(JitHelpers.UnsafeCastToStackPointer<StackCrawlMark>(ref stackMark));
		}

		// Token: 0x06005CA2 RID: 23714 RVA: 0x00144E7F File Offset: 0x0014307F
		[SecurityCritical]
		[FriendAccessAllowed]
		internal static T UnsafeCast<T>(object o) where T : class
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06005CA3 RID: 23715 RVA: 0x00144E86 File Offset: 0x00143086
		internal static int UnsafeEnumCast<T>(T val) where T : struct
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06005CA4 RID: 23716 RVA: 0x00144E8D File Offset: 0x0014308D
		internal static long UnsafeEnumCastLong<T>(T val) where T : struct
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06005CA5 RID: 23717 RVA: 0x00144E94 File Offset: 0x00143094
		[SecurityCritical]
		internal static IntPtr UnsafeCastToStackPointer<T>(ref T val)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06005CA6 RID: 23718
		[SecurityCritical]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern void UnsafeSetArrayElement(object[] target, int index, object element);

		// Token: 0x06005CA7 RID: 23719 RVA: 0x00144E9B File Offset: 0x0014309B
		[SecurityCritical]
		internal static PinningHelper GetPinningHelper(object o)
		{
			return JitHelpers.UnsafeCast<PinningHelper>(o);
		}

		// Token: 0x0400297D RID: 10621
		internal const string QCall = "QCall";
	}
}
