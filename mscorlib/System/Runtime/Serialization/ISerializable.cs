using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Serialization
{
	// Token: 0x02000708 RID: 1800
	[ComVisible(true)]
	public interface ISerializable
	{
		// Token: 0x06005098 RID: 20632
		[SecurityCritical]
		void GetObjectData(SerializationInfo info, StreamingContext context);
	}
}
