using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Threading;

namespace System
{
	// Token: 0x0200011D RID: 285
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public class OperationCanceledException : SystemException
	{
		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x060010CC RID: 4300 RVA: 0x00032BDA File Offset: 0x00030DDA
		// (set) Token: 0x060010CD RID: 4301 RVA: 0x00032BE2 File Offset: 0x00030DE2
		[__DynamicallyInvokable]
		public CancellationToken CancellationToken
		{
			[__DynamicallyInvokable]
			get
			{
				return this._cancellationToken;
			}
			private set
			{
				this._cancellationToken = value;
			}
		}

		// Token: 0x060010CE RID: 4302 RVA: 0x00032BEB File Offset: 0x00030DEB
		[__DynamicallyInvokable]
		public OperationCanceledException() : base(Environment.GetResourceString("OperationCanceled"))
		{
			base.SetErrorCode(-2146233029);
		}

		// Token: 0x060010CF RID: 4303 RVA: 0x00032C08 File Offset: 0x00030E08
		[__DynamicallyInvokable]
		public OperationCanceledException(string message) : base(message)
		{
			base.SetErrorCode(-2146233029);
		}

		// Token: 0x060010D0 RID: 4304 RVA: 0x00032C1C File Offset: 0x00030E1C
		[__DynamicallyInvokable]
		public OperationCanceledException(string message, Exception innerException) : base(message, innerException)
		{
			base.SetErrorCode(-2146233029);
		}

		// Token: 0x060010D1 RID: 4305 RVA: 0x00032C31 File Offset: 0x00030E31
		[__DynamicallyInvokable]
		public OperationCanceledException(CancellationToken token) : this()
		{
			this.CancellationToken = token;
		}

		// Token: 0x060010D2 RID: 4306 RVA: 0x00032C40 File Offset: 0x00030E40
		[__DynamicallyInvokable]
		public OperationCanceledException(string message, CancellationToken token) : this(message)
		{
			this.CancellationToken = token;
		}

		// Token: 0x060010D3 RID: 4307 RVA: 0x00032C50 File Offset: 0x00030E50
		[__DynamicallyInvokable]
		public OperationCanceledException(string message, Exception innerException, CancellationToken token) : this(message, innerException)
		{
			this.CancellationToken = token;
		}

		// Token: 0x060010D4 RID: 4308 RVA: 0x00032C61 File Offset: 0x00030E61
		protected OperationCanceledException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x040005D3 RID: 1491
		[NonSerialized]
		private CancellationToken _cancellationToken;
	}
}
