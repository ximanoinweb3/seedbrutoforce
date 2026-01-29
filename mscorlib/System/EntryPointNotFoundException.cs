using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x020000DB RID: 219
	[ComVisible(true)]
	[Serializable]
	public class EntryPointNotFoundException : TypeLoadException
	{
		// Token: 0x06000E27 RID: 3623 RVA: 0x0002BC27 File Offset: 0x00029E27
		public EntryPointNotFoundException() : base(Environment.GetResourceString("Arg_EntryPointNotFoundException"))
		{
			base.SetErrorCode(-2146233053);
		}

		// Token: 0x06000E28 RID: 3624 RVA: 0x0002BC44 File Offset: 0x00029E44
		public EntryPointNotFoundException(string message) : base(message)
		{
			base.SetErrorCode(-2146233053);
		}

		// Token: 0x06000E29 RID: 3625 RVA: 0x0002BC58 File Offset: 0x00029E58
		public EntryPointNotFoundException(string message, Exception inner) : base(message, inner)
		{
			base.SetErrorCode(-2146233053);
		}

		// Token: 0x06000E2A RID: 3626 RVA: 0x0002BC6D File Offset: 0x00029E6D
		protected EntryPointNotFoundException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
