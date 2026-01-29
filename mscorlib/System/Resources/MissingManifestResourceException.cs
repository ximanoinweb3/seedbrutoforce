using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Resources
{
	// Token: 0x02000364 RID: 868
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public class MissingManifestResourceException : SystemException
	{
		// Token: 0x06002BDB RID: 11227 RVA: 0x000A570F File Offset: 0x000A390F
		[__DynamicallyInvokable]
		public MissingManifestResourceException() : base(Environment.GetResourceString("Arg_MissingManifestResourceException"))
		{
			base.SetErrorCode(-2146233038);
		}

		// Token: 0x06002BDC RID: 11228 RVA: 0x000A572C File Offset: 0x000A392C
		[__DynamicallyInvokable]
		public MissingManifestResourceException(string message) : base(message)
		{
			base.SetErrorCode(-2146233038);
		}

		// Token: 0x06002BDD RID: 11229 RVA: 0x000A5740 File Offset: 0x000A3940
		[__DynamicallyInvokable]
		public MissingManifestResourceException(string message, Exception inner) : base(message, inner)
		{
			base.SetErrorCode(-2146233038);
		}

		// Token: 0x06002BDE RID: 11230 RVA: 0x000A5755 File Offset: 0x000A3955
		protected MissingManifestResourceException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
