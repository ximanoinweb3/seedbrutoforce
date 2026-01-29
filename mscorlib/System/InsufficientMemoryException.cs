using System;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x020000F5 RID: 245
	[Serializable]
	public sealed class InsufficientMemoryException : OutOfMemoryException
	{
		// Token: 0x06000F08 RID: 3848 RVA: 0x0002ED91 File Offset: 0x0002CF91
		public InsufficientMemoryException() : base(Exception.GetMessageFromNativeResources(Exception.ExceptionMessageKind.OutOfMemory))
		{
			base.SetErrorCode(-2146233027);
		}

		// Token: 0x06000F09 RID: 3849 RVA: 0x0002EDAA File Offset: 0x0002CFAA
		public InsufficientMemoryException(string message) : base(message)
		{
			base.SetErrorCode(-2146233027);
		}

		// Token: 0x06000F0A RID: 3850 RVA: 0x0002EDBE File Offset: 0x0002CFBE
		public InsufficientMemoryException(string message, Exception innerException) : base(message, innerException)
		{
			base.SetErrorCode(-2146233027);
		}

		// Token: 0x06000F0B RID: 3851 RVA: 0x0002EDD3 File Offset: 0x0002CFD3
		private InsufficientMemoryException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
