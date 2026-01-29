using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.IO
{
	// Token: 0x0200019D RID: 413
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public class PathTooLongException : IOException
	{
		// Token: 0x0600195D RID: 6493 RVA: 0x00054854 File Offset: 0x00052A54
		[__DynamicallyInvokable]
		public PathTooLongException() : base(Environment.GetResourceString("IO.PathTooLong"))
		{
			base.SetErrorCode(-2147024690);
		}

		// Token: 0x0600195E RID: 6494 RVA: 0x00054871 File Offset: 0x00052A71
		[__DynamicallyInvokable]
		public PathTooLongException(string message) : base(message)
		{
			base.SetErrorCode(-2147024690);
		}

		// Token: 0x0600195F RID: 6495 RVA: 0x00054885 File Offset: 0x00052A85
		[__DynamicallyInvokable]
		public PathTooLongException(string message, Exception innerException) : base(message, innerException)
		{
			base.SetErrorCode(-2147024690);
		}

		// Token: 0x06001960 RID: 6496 RVA: 0x0005489A File Offset: 0x00052A9A
		protected PathTooLongException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
