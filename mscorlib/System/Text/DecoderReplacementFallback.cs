using System;

namespace System.Text
{
	// Token: 0x02000A39 RID: 2617
	[__DynamicallyInvokable]
	[Serializable]
	public sealed class DecoderReplacementFallback : DecoderFallback
	{
		// Token: 0x06006689 RID: 26249 RVA: 0x0015993E File Offset: 0x00157B3E
		[__DynamicallyInvokable]
		public DecoderReplacementFallback() : this("?")
		{
		}

		// Token: 0x0600668A RID: 26250 RVA: 0x0015994C File Offset: 0x00157B4C
		[__DynamicallyInvokable]
		public DecoderReplacementFallback(string replacement)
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

		// Token: 0x17001194 RID: 4500
		// (get) Token: 0x0600668B RID: 26251 RVA: 0x001599CF File Offset: 0x00157BCF
		[__DynamicallyInvokable]
		public string DefaultString
		{
			[__DynamicallyInvokable]
			get
			{
				return this.strDefault;
			}
		}

		// Token: 0x0600668C RID: 26252 RVA: 0x001599D7 File Offset: 0x00157BD7
		[__DynamicallyInvokable]
		public override DecoderFallbackBuffer CreateFallbackBuffer()
		{
			return new DecoderReplacementFallbackBuffer(this);
		}

		// Token: 0x17001195 RID: 4501
		// (get) Token: 0x0600668D RID: 26253 RVA: 0x001599DF File Offset: 0x00157BDF
		[__DynamicallyInvokable]
		public override int MaxCharCount
		{
			[__DynamicallyInvokable]
			get
			{
				return this.strDefault.Length;
			}
		}

		// Token: 0x0600668E RID: 26254 RVA: 0x001599EC File Offset: 0x00157BEC
		[__DynamicallyInvokable]
		public override bool Equals(object value)
		{
			DecoderReplacementFallback decoderReplacementFallback = value as DecoderReplacementFallback;
			return decoderReplacementFallback != null && this.strDefault == decoderReplacementFallback.strDefault;
		}

		// Token: 0x0600668F RID: 26255 RVA: 0x00159A16 File Offset: 0x00157C16
		[__DynamicallyInvokable]
		public override int GetHashCode()
		{
			return this.strDefault.GetHashCode();
		}

		// Token: 0x04002D95 RID: 11669
		private string strDefault;
	}
}
