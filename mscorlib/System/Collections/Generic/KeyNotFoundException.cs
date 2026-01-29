using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Collections.Generic
{
	// Token: 0x020004AD RID: 1197
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public class KeyNotFoundException : SystemException, ISerializable
	{
		// Token: 0x060039BB RID: 14779 RVA: 0x000DAFBC File Offset: 0x000D91BC
		[__DynamicallyInvokable]
		public KeyNotFoundException() : base(Environment.GetResourceString("Arg_KeyNotFound"))
		{
			base.SetErrorCode(-2146232969);
		}

		// Token: 0x060039BC RID: 14780 RVA: 0x000DAFD9 File Offset: 0x000D91D9
		[__DynamicallyInvokable]
		public KeyNotFoundException(string message) : base(message)
		{
			base.SetErrorCode(-2146232969);
		}

		// Token: 0x060039BD RID: 14781 RVA: 0x000DAFED File Offset: 0x000D91ED
		[__DynamicallyInvokable]
		public KeyNotFoundException(string message, Exception innerException) : base(message, innerException)
		{
			base.SetErrorCode(-2146232969);
		}

		// Token: 0x060039BE RID: 14782 RVA: 0x000DB002 File Offset: 0x000D9202
		protected KeyNotFoundException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
