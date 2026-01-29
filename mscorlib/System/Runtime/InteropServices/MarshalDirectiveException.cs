using System;
using System.Runtime.Serialization;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000925 RID: 2341
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public class MarshalDirectiveException : SystemException
	{
		// Token: 0x06006084 RID: 24708 RVA: 0x00149A74 File Offset: 0x00147C74
		[__DynamicallyInvokable]
		public MarshalDirectiveException() : base(Environment.GetResourceString("Arg_MarshalDirectiveException"))
		{
			base.SetErrorCode(-2146233035);
		}

		// Token: 0x06006085 RID: 24709 RVA: 0x00149A91 File Offset: 0x00147C91
		[__DynamicallyInvokable]
		public MarshalDirectiveException(string message) : base(message)
		{
			base.SetErrorCode(-2146233035);
		}

		// Token: 0x06006086 RID: 24710 RVA: 0x00149AA5 File Offset: 0x00147CA5
		[__DynamicallyInvokable]
		public MarshalDirectiveException(string message, Exception inner) : base(message, inner)
		{
			base.SetErrorCode(-2146233035);
		}

		// Token: 0x06006087 RID: 24711 RVA: 0x00149ABA File Offset: 0x00147CBA
		protected MarshalDirectiveException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
