using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System
{
	// Token: 0x02000147 RID: 327
	[TypeForwardedFrom("System.Core, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=b77a5c561934e089")]
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	[Serializable]
	public class TimeZoneNotFoundException : Exception
	{
		// Token: 0x060013E5 RID: 5093 RVA: 0x0003BED9 File Offset: 0x0003A0D9
		public TimeZoneNotFoundException(string message) : base(message)
		{
		}

		// Token: 0x060013E6 RID: 5094 RVA: 0x0003BEE2 File Offset: 0x0003A0E2
		public TimeZoneNotFoundException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x060013E7 RID: 5095 RVA: 0x0003BEEC File Offset: 0x0003A0EC
		protected TimeZoneNotFoundException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x060013E8 RID: 5096 RVA: 0x0003BEF6 File Offset: 0x0003A0F6
		public TimeZoneNotFoundException()
		{
		}
	}
}
