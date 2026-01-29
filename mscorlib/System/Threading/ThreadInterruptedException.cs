using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Threading
{
	// Token: 0x020004EC RID: 1260
	[ComVisible(true)]
	[Serializable]
	public class ThreadInterruptedException : SystemException
	{
		// Token: 0x06003C93 RID: 15507 RVA: 0x000E234A File Offset: 0x000E054A
		public ThreadInterruptedException() : base(Exception.GetMessageFromNativeResources(Exception.ExceptionMessageKind.ThreadInterrupted))
		{
			base.SetErrorCode(-2146233063);
		}

		// Token: 0x06003C94 RID: 15508 RVA: 0x000E2363 File Offset: 0x000E0563
		public ThreadInterruptedException(string message) : base(message)
		{
			base.SetErrorCode(-2146233063);
		}

		// Token: 0x06003C95 RID: 15509 RVA: 0x000E2377 File Offset: 0x000E0577
		public ThreadInterruptedException(string message, Exception innerException) : base(message, innerException)
		{
			base.SetErrorCode(-2146233063);
		}

		// Token: 0x06003C96 RID: 15510 RVA: 0x000E238C File Offset: 0x000E058C
		protected ThreadInterruptedException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
