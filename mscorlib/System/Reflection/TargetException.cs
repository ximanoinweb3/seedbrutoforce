using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Reflection
{
	// Token: 0x020005F4 RID: 1524
	[ComVisible(true)]
	[Serializable]
	public class TargetException : ApplicationException
	{
		// Token: 0x0600478A RID: 18314 RVA: 0x00102E5B File Offset: 0x0010105B
		public TargetException()
		{
			base.SetErrorCode(-2146232829);
		}

		// Token: 0x0600478B RID: 18315 RVA: 0x00102E6E File Offset: 0x0010106E
		public TargetException(string message) : base(message)
		{
			base.SetErrorCode(-2146232829);
		}

		// Token: 0x0600478C RID: 18316 RVA: 0x00102E82 File Offset: 0x00101082
		public TargetException(string message, Exception inner) : base(message, inner)
		{
			base.SetErrorCode(-2146232829);
		}

		// Token: 0x0600478D RID: 18317 RVA: 0x00102E97 File Offset: 0x00101097
		protected TargetException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
