using System;

namespace System.Text
{
	// Token: 0x02000A44 RID: 2628
	[__DynamicallyInvokable]
	[Serializable]
	public sealed class EncoderReplacementFallback : EncoderFallback
	{
		// Token: 0x060066E9 RID: 26345 RVA: 0x0015ACDF File Offset: 0x00158EDF
		[__DynamicallyInvokable]
		public EncoderReplacementFallback() : this("?")
		{
		}

		// Token: 0x060066EA RID: 26346 RVA: 0x0015ACEC File Offset: 0x00158EEC
		[__DynamicallyInvokable]
		public EncoderReplacementFallback(string replacement)
		{
			if (replacement == null)
			{
				throw new ArgumentNullException("replacement");
			}
			bool flag = false;
			for (int i = 0; i < replacement.Length; i++)
			{
				if (char.IsSurrogate(replacement, i))
				{
					if (char.IsHighSurrogate(replacement, i))
					{
						if (flag)
						{
							break;
						}
						flag = true;
					}
					else
					{
						if (!flag)
						{
							flag = true;
							break;
						}
						flag = false;
					}
				}
				else if (flag)
				{
					break;
				}
			}
			if (flag)
			{
				throw new ArgumentException(Environment.GetResourceString("Argument_InvalidCharSequenceNoIndex", new object[]
				{
					"replacement"
				}));
			}
			this.strDefault = replacement;
		}

		// Token: 0x170011AB RID: 4523
		// (get) Token: 0x060066EB RID: 26347 RVA: 0x0015AD6F File Offset: 0x00158F6F
		[__DynamicallyInvokable]
		public string DefaultString
		{
			[__DynamicallyInvokable]
			get
			{
				return this.strDefault;
			}
		}

		// Token: 0x060066EC RID: 26348 RVA: 0x0015AD77 File Offset: 0x00158F77
		[__DynamicallyInvokable]
		public override EncoderFallbackBuffer CreateFallbackBuffer()
		{
			return new EncoderReplacementFallbackBuffer(this);
		}

		// Token: 0x170011AC RID: 4524
		// (get) Token: 0x060066ED RID: 26349 RVA: 0x0015AD7F File Offset: 0x00158F7F
		[__DynamicallyInvokable]
		public override int MaxCharCount
		{
			[__DynamicallyInvokable]
			get
			{
				return this.strDefault.Length;
			}
		}

		// Token: 0x060066EE RID: 26350 RVA: 0x0015AD8C File Offset: 0x00158F8C
		[__DynamicallyInvokable]
		public override bool Equals(object value)
		{
			EncoderReplacementFallback encoderReplacementFallback = value as EncoderReplacementFallback;
			return encoderReplacementFallback != null && this.strDefault == encoderReplacementFallback.strDefault;
		}

		// Token: 0x060066EF RID: 26351 RVA: 0x0015ADB6 File Offset: 0x00158FB6
		[__DynamicallyInvokable]
		public override int GetHashCode()
		{
			return this.strDefault.GetHashCode();
		}

		// Token: 0x04002DB7 RID: 11703
		private string strDefault;
	}
}
