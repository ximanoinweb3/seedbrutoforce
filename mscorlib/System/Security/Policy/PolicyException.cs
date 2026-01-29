using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Security.Policy
{
	// Token: 0x02000336 RID: 822
	[ComVisible(true)]
	[Serializable]
	public class PolicyException : SystemException
	{
		// Token: 0x060029AA RID: 10666 RVA: 0x00099E2B File Offset: 0x0009802B
		public PolicyException() : base(Environment.GetResourceString("Policy_Default"))
		{
			base.HResult = -2146233322;
		}

		// Token: 0x060029AB RID: 10667 RVA: 0x00099E48 File Offset: 0x00098048
		public PolicyException(string message) : base(message)
		{
			base.HResult = -2146233322;
		}

		// Token: 0x060029AC RID: 10668 RVA: 0x00099E5C File Offset: 0x0009805C
		public PolicyException(string message, Exception exception) : base(message, exception)
		{
			base.HResult = -2146233322;
		}

		// Token: 0x060029AD RID: 10669 RVA: 0x00099E71 File Offset: 0x00098071
		protected PolicyException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x060029AE RID: 10670 RVA: 0x00099E7B File Offset: 0x0009807B
		internal PolicyException(string message, int hresult) : base(message)
		{
			base.HResult = hresult;
		}

		// Token: 0x060029AF RID: 10671 RVA: 0x00099E8B File Offset: 0x0009808B
		internal PolicyException(string message, int hresult, Exception exception) : base(message, exception)
		{
			base.HResult = hresult;
		}
	}
}
