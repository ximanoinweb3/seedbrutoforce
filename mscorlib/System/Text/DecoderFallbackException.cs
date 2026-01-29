using System;
using System.Runtime.Serialization;

namespace System.Text
{
	// Token: 0x02000A36 RID: 2614
	[__DynamicallyInvokable]
	[Serializable]
	public sealed class DecoderFallbackException : ArgumentException
	{
		// Token: 0x06006670 RID: 26224 RVA: 0x001595D5 File Offset: 0x001577D5
		[__DynamicallyInvokable]
		public DecoderFallbackException() : base(Environment.GetResourceString("Arg_ArgumentException"))
		{
			base.SetErrorCode(-2147024809);
		}

		// Token: 0x06006671 RID: 26225 RVA: 0x001595F2 File Offset: 0x001577F2
		[__DynamicallyInvokable]
		public DecoderFallbackException(string message) : base(message)
		{
			base.SetErrorCode(-2147024809);
		}

		// Token: 0x06006672 RID: 26226 RVA: 0x00159606 File Offset: 0x00157806
		[__DynamicallyInvokable]
		public DecoderFallbackException(string message, Exception innerException) : base(message, innerException)
		{
			base.SetErrorCode(-2147024809);
		}

		// Token: 0x06006673 RID: 26227 RVA: 0x0015961B File Offset: 0x0015781B
		internal DecoderFallbackException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x06006674 RID: 26228 RVA: 0x00159625 File Offset: 0x00157825
		[__DynamicallyInvokable]
		public DecoderFallbackException(string message, byte[] bytesUnknown, int index) : base(message)
		{
			this.bytesUnknown = bytesUnknown;
			this.index = index;
		}

		// Token: 0x1700118C RID: 4492
		// (get) Token: 0x06006675 RID: 26229 RVA: 0x0015963C File Offset: 0x0015783C
		[__DynamicallyInvokable]
		public byte[] BytesUnknown
		{
			[__DynamicallyInvokable]
			get
			{
				return this.bytesUnknown;
			}
		}

		// Token: 0x1700118D RID: 4493
		// (get) Token: 0x06006676 RID: 26230 RVA: 0x00159644 File Offset: 0x00157844
		[__DynamicallyInvokable]
		public int Index
		{
			[__DynamicallyInvokable]
			get
			{
				return this.index;
			}
		}

		// Token: 0x04002D8D RID: 11661
		private byte[] bytesUnknown;

		// Token: 0x04002D8E RID: 11662
		private int index;
	}
}
