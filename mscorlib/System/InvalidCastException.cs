using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x020000FF RID: 255
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public class InvalidCastException : SystemException
	{
		// Token: 0x06000FAC RID: 4012 RVA: 0x000301AD File Offset: 0x0002E3AD
		[__DynamicallyInvokable]
		public InvalidCastException() : base(Environment.GetResourceString("Arg_InvalidCastException"))
		{
			base.SetErrorCode(-2147467262);
		}

		// Token: 0x06000FAD RID: 4013 RVA: 0x000301CA File Offset: 0x0002E3CA
		[__DynamicallyInvokable]
		public InvalidCastException(string message) : base(message)
		{
			base.SetErrorCode(-2147467262);
		}

		// Token: 0x06000FAE RID: 4014 RVA: 0x000301DE File Offset: 0x0002E3DE
		[__DynamicallyInvokable]
		public InvalidCastException(string message, Exception innerException) : base(message, innerException)
		{
			base.SetErrorCode(-2147467262);
		}

		// Token: 0x06000FAF RID: 4015 RVA: 0x000301F3 File Offset: 0x0002E3F3
		protected InvalidCastException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x06000FB0 RID: 4016 RVA: 0x000301FD File Offset: 0x0002E3FD
		[__DynamicallyInvokable]
		public InvalidCastException(string message, int errorCode) : base(message)
		{
			base.SetErrorCode(errorCode);
		}
	}
}
