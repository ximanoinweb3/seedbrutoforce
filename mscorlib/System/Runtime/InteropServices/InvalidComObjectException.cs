using System;
using System.Runtime.Serialization;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200093B RID: 2363
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public class InvalidComObjectException : SystemException
	{
		// Token: 0x06006100 RID: 24832 RVA: 0x0014ACB9 File Offset: 0x00148EB9
		[__DynamicallyInvokable]
		public InvalidComObjectException() : base(Environment.GetResourceString("Arg_InvalidComObjectException"))
		{
			base.SetErrorCode(-2146233049);
		}

		// Token: 0x06006101 RID: 24833 RVA: 0x0014ACD6 File Offset: 0x00148ED6
		[__DynamicallyInvokable]
		public InvalidComObjectException(string message) : base(message)
		{
			base.SetErrorCode(-2146233049);
		}

		// Token: 0x06006102 RID: 24834 RVA: 0x0014ACEA File Offset: 0x00148EEA
		[__DynamicallyInvokable]
		public InvalidComObjectException(string message, Exception inner) : base(message, inner)
		{
			base.SetErrorCode(-2146233049);
		}

		// Token: 0x06006103 RID: 24835 RVA: 0x0014ACFF File Offset: 0x00148EFF
		protected InvalidComObjectException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
