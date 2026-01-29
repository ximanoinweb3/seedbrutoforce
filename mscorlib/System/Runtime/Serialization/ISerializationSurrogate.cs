using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Serialization
{
	// Token: 0x02000709 RID: 1801
	[ComVisible(true)]
	public interface ISerializationSurrogate
	{
		// Token: 0x06005099 RID: 20633
		[SecurityCritical]
		void GetObjectData(object obj, SerializationInfo info, StreamingContext context);

		// Token: 0x0600509A RID: 20634
		[SecurityCritical]
		object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector);
	}
}
