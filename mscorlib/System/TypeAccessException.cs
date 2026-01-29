using System;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x02000149 RID: 329
	[__DynamicallyInvokable]
	[Serializable]
	public class TypeAccessException : TypeLoadException
	{
		// Token: 0x060014AC RID: 5292 RVA: 0x0003D4DE File Offset: 0x0003B6DE
		[__DynamicallyInvokable]
		public TypeAccessException() : base(Environment.GetResourceString("Arg_TypeAccessException"))
		{
			base.SetErrorCode(-2146233021);
		}

		// Token: 0x060014AD RID: 5293 RVA: 0x0003D4FB File Offset: 0x0003B6FB
		[__DynamicallyInvokable]
		public TypeAccessException(string message) : base(message)
		{
			base.SetErrorCode(-2146233021);
		}

		// Token: 0x060014AE RID: 5294 RVA: 0x0003D50F File Offset: 0x0003B70F
		[__DynamicallyInvokable]
		public TypeAccessException(string message, Exception inner) : base(message, inner)
		{
			base.SetErrorCode(-2146233021);
		}

		// Token: 0x060014AF RID: 5295 RVA: 0x0003D524 File Offset: 0x0003B724
		protected TypeAccessException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
			base.SetErrorCode(-2146233021);
		}
	}
}
