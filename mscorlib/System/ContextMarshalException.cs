using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x020000CA RID: 202
	[ComVisible(true)]
	[Serializable]
	public class ContextMarshalException : SystemException
	{
		// Token: 0x06000BA3 RID: 2979 RVA: 0x000250AB File Offset: 0x000232AB
		public ContextMarshalException() : base(Environment.GetResourceString("Arg_ContextMarshalException"))
		{
			base.SetErrorCode(-2146233084);
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x000250C8 File Offset: 0x000232C8
		public ContextMarshalException(string message) : base(message)
		{
			base.SetErrorCode(-2146233084);
		}

		// Token: 0x06000BA5 RID: 2981 RVA: 0x000250DC File Offset: 0x000232DC
		public ContextMarshalException(string message, Exception inner) : base(message, inner)
		{
			base.SetErrorCode(-2146233084);
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x000250F1 File Offset: 0x000232F1
		protected ContextMarshalException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
