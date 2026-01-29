using System;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Metadata;

namespace System.Runtime.Serialization.Formatters
{
	// Token: 0x0200073A RID: 1850
	[SoapType(Embedded = true)]
	[ComVisible(true)]
	[Serializable]
	public sealed class ServerFault
	{
		// Token: 0x06005205 RID: 20997 RVA: 0x0011F46D File Offset: 0x0011D66D
		internal ServerFault(Exception exception)
		{
			this.exception = exception;
		}

		// Token: 0x06005206 RID: 20998 RVA: 0x0011F47C File Offset: 0x0011D67C
		public ServerFault(string exceptionType, string message, string stackTrace)
		{
			this.exceptionType = exceptionType;
			this.message = message;
			this.stackTrace = stackTrace;
		}

		// Token: 0x17000DB3 RID: 3507
		// (get) Token: 0x06005207 RID: 20999 RVA: 0x0011F499 File Offset: 0x0011D699
		// (set) Token: 0x06005208 RID: 21000 RVA: 0x0011F4A1 File Offset: 0x0011D6A1
		public string ExceptionType
		{
			get
			{
				return this.exceptionType;
			}
			set
			{
				this.exceptionType = value;
			}
		}

		// Token: 0x17000DB4 RID: 3508
		// (get) Token: 0x06005209 RID: 21001 RVA: 0x0011F4AA File Offset: 0x0011D6AA
		// (set) Token: 0x0600520A RID: 21002 RVA: 0x0011F4B2 File Offset: 0x0011D6B2
		public string ExceptionMessage
		{
			get
			{
				return this.message;
			}
			set
			{
				this.message = value;
			}
		}

		// Token: 0x17000DB5 RID: 3509
		// (get) Token: 0x0600520B RID: 21003 RVA: 0x0011F4BB File Offset: 0x0011D6BB
		// (set) Token: 0x0600520C RID: 21004 RVA: 0x0011F4C3 File Offset: 0x0011D6C3
		public string StackTrace
		{
			get
			{
				return this.stackTrace;
			}
			set
			{
				this.stackTrace = value;
			}
		}

		// Token: 0x17000DB6 RID: 3510
		// (get) Token: 0x0600520D RID: 21005 RVA: 0x0011F4CC File Offset: 0x0011D6CC
		internal Exception Exception
		{
			get
			{
				return this.exception;
			}
		}

		// Token: 0x04002425 RID: 9253
		private string exceptionType;

		// Token: 0x04002426 RID: 9254
		private string message;

		// Token: 0x04002427 RID: 9255
		private string stackTrace;

		// Token: 0x04002428 RID: 9256
		private Exception exception;
	}
}
