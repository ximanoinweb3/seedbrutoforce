using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Reflection
{
	// Token: 0x02000582 RID: 1410
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public sealed class AmbiguousMatchException : SystemException
	{
		// Token: 0x06004242 RID: 16962 RVA: 0x000F5CDD File Offset: 0x000F3EDD
		[__DynamicallyInvokable]
		public AmbiguousMatchException() : base(Environment.GetResourceString("RFLCT.Ambiguous"))
		{
			base.SetErrorCode(-2147475171);
		}

		// Token: 0x06004243 RID: 16963 RVA: 0x000F5CFA File Offset: 0x000F3EFA
		[__DynamicallyInvokable]
		public AmbiguousMatchException(string message) : base(message)
		{
			base.SetErrorCode(-2147475171);
		}

		// Token: 0x06004244 RID: 16964 RVA: 0x000F5D0E File Offset: 0x000F3F0E
		[__DynamicallyInvokable]
		public AmbiguousMatchException(string message, Exception inner) : base(message, inner)
		{
			base.SetErrorCode(-2147475171);
		}

		// Token: 0x06004245 RID: 16965 RVA: 0x000F5D23 File Offset: 0x000F3F23
		internal AmbiguousMatchException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
