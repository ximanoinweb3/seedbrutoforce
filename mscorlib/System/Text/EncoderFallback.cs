using System;
using System.Threading;

namespace System.Text
{
	// Token: 0x02000A42 RID: 2626
	[__DynamicallyInvokable]
	[Serializable]
	public abstract class EncoderFallback
	{
		// Token: 0x170011A6 RID: 4518
		// (get) Token: 0x060066D7 RID: 26327 RVA: 0x0015AA38 File Offset: 0x00158C38
		private static object InternalSyncObject
		{
			get
			{
				if (EncoderFallback.s_InternalSyncObject == null)
				{
					object value = new object();
					Interlocked.CompareExchange<object>(ref EncoderFallback.s_InternalSyncObject, value, null);
				}
				return EncoderFallback.s_InternalSyncObject;
			}
		}

		// Token: 0x170011A7 RID: 4519
		// (get) Token: 0x060066D8 RID: 26328 RVA: 0x0015AA64 File Offset: 0x00158C64
		[__DynamicallyInvokable]
		public static EncoderFallback ReplacementFallback
		{
			[__DynamicallyInvokable]
			get
			{
				if (EncoderFallback.replacementFallback == null)
				{
					object internalSyncObject = EncoderFallback.InternalSyncObject;
					lock (internalSyncObject)
					{
						if (EncoderFallback.replacementFallback == null)
						{
							EncoderFallback.replacementFallback = new EncoderReplacementFallback();
						}
					}
				}
				return EncoderFallback.replacementFallback;
			}
		}

		// Token: 0x170011A8 RID: 4520
		// (get) Token: 0x060066D9 RID: 26329 RVA: 0x0015AAC4 File Offset: 0x00158CC4
		[__DynamicallyInvokable]
		public static EncoderFallback ExceptionFallback
		{
			[__DynamicallyInvokable]
			get
			{
				if (EncoderFallback.exceptionFallback == null)
				{
					object internalSyncObject = EncoderFallback.InternalSyncObject;
					lock (internalSyncObject)
					{
						if (EncoderFallback.exceptionFallback == null)
						{
							EncoderFallback.exceptionFallback = new EncoderExceptionFallback();
						}
					}
				}
				return EncoderFallback.exceptionFallback;
			}
		}

		// Token: 0x060066DA RID: 26330
		[__DynamicallyInvokable]
		public abstract EncoderFallbackBuffer CreateFallbackBuffer();

		// Token: 0x170011A9 RID: 4521
		// (get) Token: 0x060066DB RID: 26331
		[__DynamicallyInvokable]
		public abstract int MaxCharCount { [__DynamicallyInvokable] get; }

		// Token: 0x060066DC RID: 26332 RVA: 0x0015AB24 File Offset: 0x00158D24
		[__DynamicallyInvokable]
		protected EncoderFallback()
		{
		}

		// Token: 0x04002DAB RID: 11691
		internal bool bIsMicrosoftBestFitFallback;

		// Token: 0x04002DAC RID: 11692
		private static volatile EncoderFallback replacementFallback;

		// Token: 0x04002DAD RID: 11693
		private static volatile EncoderFallback exceptionFallback;

		// Token: 0x04002DAE RID: 11694
		private static object s_InternalSyncObject;
	}
}
