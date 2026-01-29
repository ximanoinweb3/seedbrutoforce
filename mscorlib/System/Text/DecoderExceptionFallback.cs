using System;

namespace System.Text
{
	// Token: 0x02000A34 RID: 2612
	[__DynamicallyInvokable]
	[Serializable]
	public sealed class DecoderExceptionFallback : DecoderFallback
	{
		// Token: 0x06006665 RID: 26213 RVA: 0x001594EB File Offset: 0x001576EB
		[__DynamicallyInvokable]
		public DecoderExceptionFallback()
		{
		}

		// Token: 0x06006666 RID: 26214 RVA: 0x001594F3 File Offset: 0x001576F3
		[__DynamicallyInvokable]
		public override DecoderFallbackBuffer CreateFallbackBuffer()
		{
			return new DecoderExceptionFallbackBuffer();
		}

		// Token: 0x1700118A RID: 4490
		// (get) Token: 0x06006667 RID: 26215 RVA: 0x001594FA File Offset: 0x001576FA
		[__DynamicallyInvokable]
		public override int MaxCharCount
		{
			[__DynamicallyInvokable]
			get
			{
				return 0;
			}
		}

		// Token: 0x06006668 RID: 26216 RVA: 0x00159500 File Offset: 0x00157700
		[__DynamicallyInvokable]
		public override bool Equals(object value)
		{
			return value is DecoderExceptionFallback;
		}

		// Token: 0x06006669 RID: 26217 RVA: 0x0015951A File Offset: 0x0015771A
		[__DynamicallyInvokable]
		public override int GetHashCode()
		{
			return 879;
		}
	}
}
