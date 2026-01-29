using System;

namespace System.Text
{
	// Token: 0x02000A3F RID: 2623
	[__DynamicallyInvokable]
	[Serializable]
	public sealed class EncoderExceptionFallback : EncoderFallback
	{
		// Token: 0x060066C1 RID: 26305 RVA: 0x0015A7D3 File Offset: 0x001589D3
		[__DynamicallyInvokable]
		public EncoderExceptionFallback()
		{
		}

		// Token: 0x060066C2 RID: 26306 RVA: 0x0015A7DB File Offset: 0x001589DB
		[__DynamicallyInvokable]
		public override EncoderFallbackBuffer CreateFallbackBuffer()
		{
			return new EncoderExceptionFallbackBuffer();
		}

		// Token: 0x170011A0 RID: 4512
		// (get) Token: 0x060066C3 RID: 26307 RVA: 0x0015A7E2 File Offset: 0x001589E2
		[__DynamicallyInvokable]
		public override int MaxCharCount
		{
			[__DynamicallyInvokable]
			get
			{
				return 0;
			}
		}

		// Token: 0x060066C4 RID: 26308 RVA: 0x0015A7E8 File Offset: 0x001589E8
		[__DynamicallyInvokable]
		public override bool Equals(object value)
		{
			return value is EncoderExceptionFallback;
		}

		// Token: 0x060066C5 RID: 26309 RVA: 0x0015A802 File Offset: 0x00158A02
		[__DynamicallyInvokable]
		public override int GetHashCode()
		{
			return 654;
		}
	}
}
