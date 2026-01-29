using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Threading
{
	// Token: 0x020004D2 RID: 1234
	[TypeForwardedFrom("System.Core, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=b77a5c561934e089")]
	[__DynamicallyInvokable]
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	[Serializable]
	public class LockRecursionException : Exception
	{
		// Token: 0x06003B33 RID: 15155 RVA: 0x000DF841 File Offset: 0x000DDA41
		[__DynamicallyInvokable]
		public LockRecursionException()
		{
		}

		// Token: 0x06003B34 RID: 15156 RVA: 0x000DF849 File Offset: 0x000DDA49
		[__DynamicallyInvokable]
		public LockRecursionException(string message) : base(message)
		{
		}

		// Token: 0x06003B35 RID: 15157 RVA: 0x000DF852 File Offset: 0x000DDA52
		protected LockRecursionException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x06003B36 RID: 15158 RVA: 0x000DF85C File Offset: 0x000DDA5C
		[__DynamicallyInvokable]
		public LockRecursionException(string message, Exception innerException) : base(message, innerException)
		{
		}
	}
}
