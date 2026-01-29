using System;
using System.Globalization;
using System.Runtime.Serialization;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000919 RID: 2329
	[ComVisible(true)]
	[Serializable]
	public class ExternalException : SystemException
	{
		// Token: 0x06005F50 RID: 24400 RVA: 0x00147710 File Offset: 0x00145910
		public ExternalException() : base(Environment.GetResourceString("Arg_ExternalException"))
		{
			base.SetErrorCode(-2147467259);
		}

		// Token: 0x06005F51 RID: 24401 RVA: 0x0014772D File Offset: 0x0014592D
		public ExternalException(string message) : base(message)
		{
			base.SetErrorCode(-2147467259);
		}

		// Token: 0x06005F52 RID: 24402 RVA: 0x00147741 File Offset: 0x00145941
		public ExternalException(string message, Exception inner) : base(message, inner)
		{
			base.SetErrorCode(-2147467259);
		}

		// Token: 0x06005F53 RID: 24403 RVA: 0x00147756 File Offset: 0x00145956
		public ExternalException(string message, int errorCode) : base(message)
		{
			base.SetErrorCode(errorCode);
		}

		// Token: 0x06005F54 RID: 24404 RVA: 0x00147766 File Offset: 0x00145966
		protected ExternalException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x170010E1 RID: 4321
		// (get) Token: 0x06005F55 RID: 24405 RVA: 0x00147770 File Offset: 0x00145970
		public virtual int ErrorCode
		{
			get
			{
				return base.HResult;
			}
		}

		// Token: 0x06005F56 RID: 24406 RVA: 0x00147778 File Offset: 0x00145978
		public override string ToString()
		{
			string message = this.Message;
			string str = base.GetType().ToString();
			string text = str + " (0x" + base.HResult.ToString("X8", CultureInfo.InvariantCulture) + ")";
			if (!string.IsNullOrEmpty(message))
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
