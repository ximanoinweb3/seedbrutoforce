using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;

namespace System.Threading
{
	// Token: 0x020004EB RID: 1259
	[ComVisible(true)]
	[Serializable]
	public sealed class ThreadAbortException : SystemException
	{
		// Token: 0x06003C90 RID: 15504 RVA: 0x000E231B File Offset: 0x000E051B
		internal ThreadAbortException() : base(Exception.GetMessageFromNativeResources(Exception.ExceptionMessageKind.ThreadAbort))
		{
			base.SetErrorCode(-2146233040);
		}

		// Token: 0x06003C91 RID: 15505 RVA: 0x000E2334 File Offset: 0x000E0534
		internal ThreadAbortException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x17000920 RID: 2336
		// (get) Token: 0x06003C92 RID: 15506 RVA: 0x000E233E File Offset: 0x000E053E
		public object ExceptionState
		{
			[SecuritySafeCritical]
			get
			{
				return Thread.CurrentThread.AbortReason;
			}
		}
	}
}
