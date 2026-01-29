using System;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200091F RID: 2335
	[Guid("b36b5c63-42ef-38bc-a07e-0b34c98f164a")]
	[InterfaceType(ComInterfaceType.InterfaceIsDual)]
	[CLSCompliant(false)]
	[ComVisible(true)]
	public interface _Exception
	{
		// Token: 0x06005F87 RID: 24455
		string ToString();

		// Token: 0x06005F88 RID: 24456
		bool Equals(object obj);

		// Token: 0x06005F89 RID: 24457
		int GetHashCode();

		// Token: 0x06005F8A RID: 24458
		Type GetType();

		// Token: 0x170010E6 RID: 4326
		// (get) Token: 0x06005F8B RID: 24459
		string Message { get; }

		// Token: 0x06005F8C RID: 24460
		Exception GetBaseException();

		// Token: 0x170010E7 RID: 4327
		// (get) Token: 0x06005F8D RID: 24461
		string StackTrace { get; }

		// Token: 0x170010E8 RID: 4328
		// (get) Token: 0x06005F8E RID: 24462
		// (set) Token: 0x06005F8F RID: 24463
		string HelpLink { get; set; }

		// Token: 0x170010E9 RID: 4329
		// (get) Token: 0x06005F90 RID: 24464
		// (set) Token: 0x06005F91 RID: 24465
		string Source { get; set; }

		// Token: 0x06005F92 RID: 24466
		[SecurityCritical]
		void GetObjectData(SerializationInfo info, StreamingContext context);

		// Token: 0x170010EA RID: 4330
		// (get) Token: 0x06005F93 RID: 24467
		Exception InnerException { get; }

		// Token: 0x170010EB RID: 4331
		// (get) Token: 0x06005F94 RID: 24468
		MethodBase TargetSite { get; }
	}
}
