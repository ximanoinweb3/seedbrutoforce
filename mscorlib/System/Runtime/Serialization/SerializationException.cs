using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Serialization
{
	// Token: 0x02000712 RID: 1810
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public class SerializationException : SystemException
	{
		// Token: 0x060050AB RID: 20651 RVA: 0x0011B387 File Offset: 0x00119587
		[__DynamicallyInvokable]
		public SerializationException() : base(SerializationException._nullMessage)
		{
			base.SetErrorCode(-2146233076);
		}

		// Token: 0x060050AC RID: 20652 RVA: 0x0011B39F File Offset: 0x0011959F
		[__DynamicallyInvokable]
		public SerializationException(string message) : base(message)
		{
			base.SetErrorCode(-2146233076);
		}

		// Token: 0x060050AD RID: 20653 RVA: 0x0011B3B3 File Offset: 0x001195B3
		[__DynamicallyInvokable]
		public SerializationException(string message, Exception innerException) : base(message, innerException)
		{
			base.SetErrorCode(-2146233076);
		}

		// Token: 0x060050AE RID: 20654 RVA: 0x0011B3C8 File Offset: 0x001195C8
		protected SerializationException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x04002389 RID: 9097
		private static string _nullMessage = Environment.GetResourceString("Arg_SerializationException");
	}
}
