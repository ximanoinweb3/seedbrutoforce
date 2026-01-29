using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security;
using Microsoft.Win32;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000917 RID: 2327
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public class COMException : ExternalException
	{
		// Token: 0x06005F3C RID: 24380 RVA: 0x00147529 File Offset: 0x00145729
		[__DynamicallyInvokable]
		public COMException() : base(Environment.GetResourceString("Arg_COMException"))
		{
			base.SetErrorCode(-2147467259);
		}

		// Token: 0x06005F3D RID: 24381 RVA: 0x00147546 File Offset: 0x00145746
		[__DynamicallyInvokable]
		public COMException(string message) : base(message)
		{
			base.SetErrorCode(-2147467259);
		}

		// Token: 0x06005F3E RID: 24382 RVA: 0x0014755A File Offset: 0x0014575A
		[__DynamicallyInvokable]
		public COMException(string message, Exception inner) : base(message, inner)
		{
			base.SetErrorCode(-2147467259);
		}

		// Token: 0x06005F3F RID: 24383 RVA: 0x0014756F File Offset: 0x0014576F
		[__DynamicallyInvokable]
		public COMException(string message, int errorCode) : base(message)
		{
			base.SetErrorCode(errorCode);
		}

		// Token: 0x06005F40 RID: 24384 RVA: 0x0014757F File Offset: 0x0014577F
		[SecuritySafeCritical]
		internal COMException(int hresult) : base(Win32Native.GetMessage(hresult))
		{
			base.SetErrorCode(hresult);
		}

		// Token: 0x06005F41 RID: 24385 RVA: 0x00147594 File Offset: 0x00145794
		internal COMException(string message, int hresult, Exception inner) : base(message, inner)
		{
			base.SetErrorCode(hresult);
		}

		// Token: 0x06005F42 RID: 24386 RVA: 0x001475A5 File Offset: 0x001457A5
		protected COMException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x06005F43 RID: 24387 RVA: 0x001475B0 File Offset: 0x001457B0
		public override string ToString()
		{
			string message = this.Message;
			string str = base.GetType().ToString();
			string text = str + " (0x" + base.HResult.ToString("X8", CultureInfo.InvariantCulture) + ")";
			if (message != null && message.Length > 0)
			{
				text = text + ": " + message;
			}
			Exception innerException = base.InnerException;
			if (innerException != null)
			{
				text = text + " ---> " + innerException.ToString();
			}
			if (this.StackTrace != null)
			{
				text = text + Environment.NewLine + this.StackTrace;
			}
			return text;
		}
	}
}
