using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Reflection
{
	// Token: 0x020005A1 RID: 1441
	[ComVisible(true)]
	[Serializable]
	public class CustomAttributeFormatException : FormatException
	{
		// Token: 0x060043B3 RID: 17331 RVA: 0x000F8804 File Offset: 0x000F6A04
		public CustomAttributeFormatException() : base(Environment.GetResourceString("Arg_CustomAttributeFormatException"))
		{
			base.SetErrorCode(-2146232827);
		}

		// Token: 0x060043B4 RID: 17332 RVA: 0x000F8821 File Offset: 0x000F6A21
		public CustomAttributeFormatException(string message) : base(message)
		{
			base.SetErrorCode(-2146232827);
		}

		// Token: 0x060043B5 RID: 17333 RVA: 0x000F8835 File Offset: 0x000F6A35
		public CustomAttributeFormatException(string message, Exception inner) : base(message, inner)
		{
			base.SetErrorCode(-2146232827);
		}

		// Token: 0x060043B6 RID: 17334 RVA: 0x000F884A File Offset: 0x000F6A4A
		protected CustomAttributeFormatException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
