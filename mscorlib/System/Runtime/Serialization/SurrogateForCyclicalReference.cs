using System;
using System.Security;

namespace System.Runtime.Serialization
{
	// Token: 0x02000703 RID: 1795
	internal sealed class SurrogateForCyclicalReference : ISerializationSurrogate
	{
		// Token: 0x0600507A RID: 20602 RVA: 0x0011B27A File Offset: 0x0011947A
		internal SurrogateForCyclicalReference(ISerializationSurrogate innerSurrogate)
		{
			if (innerSurrogate == null)
			{
				throw new ArgumentNullException("innerSurrogate");
			}
			this.innerSurrogate = innerSurrogate;
		}

		// Token: 0x0600507B RID: 20603 RVA: 0x0011B297 File Offset: 0x00119497
		[SecurityCritical]
		public void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
		{
			this.innerSurrogate.GetObjectData(obj, info, context);
		}

		// Token: 0x0600507C RID: 20604 RVA: 0x0011B2A7 File Offset: 0x001194A7
		[SecurityCritical]
		public object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			return this.innerSurrogate.SetObjectData(obj, info, context, selector);
		}

		// Token: 0x04002384 RID: 9092
		private ISerializationSurrogate innerSurrogate;
	}
}
