using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;

namespace System.Reflection
{
	// Token: 0x020005DD RID: 1501
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public sealed class Missing : ISerializable
	{
		// Token: 0x0600465F RID: 18015 RVA: 0x000FFFD7 File Offset: 0x000FE1D7
		private Missing()
		{
		}

		// Token: 0x06004660 RID: 18016 RVA: 0x000FFFDF File Offset: 0x000FE1DF
		[SecurityCritical]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			UnitySerializationHolder.GetUnitySerializationInfo(info, this);
		}

		// Token: 0x04001CF2 RID: 7410
		[__DynamicallyInvokable]
		public static readonly Missing Value = new Missing();
	}
}
