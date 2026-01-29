using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x02000117 RID: 279
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public class NullReferenceException : SystemException
	{
		// Token: 0x06001085 RID: 4229 RVA: 0x0003167D File Offset: 0x0002F87D
		[__DynamicallyInvokable]
		public NullReferenceException() : base(Environment.GetResourceString("Arg_NullReferenceException"))
		{
			base.SetErrorCode(-2147467261);
		}

		// Token: 0x06001086 RID: 4230 RVA: 0x0003169A File Offset: 0x0002F89A
		[__DynamicallyInvokable]
		public NullReferenceException(string message) : base(message)
		{
			base.SetErrorCode(-2147467261);
		}

		// Token: 0x06001087 RID: 4231 RVA: 0x000316AE File Offset: 0x0002F8AE
		[__DynamicallyInvokable]
		public NullReferenceException(string message, Exception innerException) : base(message, innerException)
		{
			base.SetErrorCode(-2147467261);
		}

		// Token: 0x06001088 RID: 4232 RVA: 0x000316C3 File Offset: 0x0002F8C3
		protected NullReferenceException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
