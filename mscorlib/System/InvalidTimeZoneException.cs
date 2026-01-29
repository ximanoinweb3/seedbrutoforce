using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System
{
	// Token: 0x02000102 RID: 258
	[TypeForwardedFrom("System.Core, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=b77a5c561934e089")]
	[__DynamicallyInvokable]
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	[Serializable]
	public class InvalidTimeZoneException : Exception
	{
		// Token: 0x06000FB9 RID: 4025 RVA: 0x000302AD File Offset: 0x0002E4AD
		[__DynamicallyInvokable]
		public InvalidTimeZoneException(string message) : base(message)
		{
		}

		// Token: 0x06000FBA RID: 4026 RVA: 0x000302B6 File Offset: 0x0002E4B6
		[__DynamicallyInvokable]
		public InvalidTimeZoneException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000FBB RID: 4027 RVA: 0x000302C0 File Offset: 0x0002E4C0
		protected InvalidTimeZoneException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x06000FBC RID: 4028 RVA: 0x000302CA File Offset: 0x0002E4CA
		[__DynamicallyInvokable]
		public InvalidTimeZoneException()
		{
		}
	}
}
