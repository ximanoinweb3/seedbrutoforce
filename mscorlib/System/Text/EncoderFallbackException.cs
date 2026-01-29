using System;
using System.Runtime.Serialization;

namespace System.Text
{
	// Token: 0x02000A41 RID: 2625
	[__DynamicallyInvokable]
	[Serializable]
	public sealed class EncoderFallbackException : ArgumentException
	{
		// Token: 0x060066CC RID: 26316 RVA: 0x0015A8FE File Offset: 0x00158AFE
		[__DynamicallyInvokable]
		public EncoderFallbackException() : base(Environment.GetResourceString("Arg_ArgumentException"))
		{
			base.SetErrorCode(-2147024809);
		}

		// Token: 0x060066CD RID: 26317 RVA: 0x0015A91B File Offset: 0x00158B1B
		[__DynamicallyInvokable]
		public EncoderFallbackException(string message) : base(message)
		{
			base.SetErrorCode(-2147024809);
		}

		// Token: 0x060066CE RID: 26318 RVA: 0x0015A92F File Offset: 0x00158B2F
		[__DynamicallyInvokable]
		public EncoderFallbackException(string message, Exception innerException) : base(message, innerException)
		{
			base.SetErrorCode(-2147024809);
		}

		// Token: 0x060066CF RID: 26319 RVA: 0x0015A944 File Offset: 0x00158B44
		internal EncoderFallbackException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x060066D0 RID: 26320 RVA: 0x0015A94E File Offset: 0x00158B4E
		internal EncoderFallbackException(string message, char charUnknown, int index) : base(message)
		{
			this.charUnknown = charUnknown;
			this.index = index;
		}

		// Token: 0x060066D1 RID: 26321 RVA: 0x0015A968 File Offset: 0x00158B68
		internal EncoderFallbackException(string message, char charUnknownHigh, char charUnknownLow, int index) : base(message)
		{
			if (!char.IsHighSurrogate(charUnknownHigh))
			{
				throw new ArgumentOutOfRangeException("charUnknownHigh", Environment.GetResourceString("ArgumentOutOfRange_Range", new object[]
				{
					55296,
					56319
				}));
			}
			if (!char.IsLowSurrogate(charUnknownLow))
			{
				throw new ArgumentOutOfRangeException("CharUnknownLow", Environment.GetResourceString("ArgumentOutOfRange_Range", new object[]
				{
					56320,
					57343
				}));
			}
			this.charUnknownHigh = charUnknownHigh;
			this.charUnknownLow = charUnknownLow;
			this.index = index;
		}

		// Token: 0x170011A2 RID: 4514
		// (get) Token: 0x060066D2 RID: 26322 RVA: 0x0015AA0C File Offset: 0x00158C0C
		[__DynamicallyInvokable]
		public char CharUnknown
		{
			[__DynamicallyInvokable]
			get
			{
				return this.charUnknown;
			}
		}

		// Token: 0x170011A3 RID: 4515
		// (get) Token: 0x060066D3 RID: 26323 RVA: 0x0015AA14 File Offset: 0x00158C14
		[__DynamicallyInvokable]
		public char CharUnknownHigh
		{
			[__DynamicallyInvokable]
			get
			{
				return this.charUnknownHigh;
			}
		}

		// Token: 0x170011A4 RID: 4516
		// (get) Token: 0x060066D4 RID: 26324 RVA: 0x0015AA1C File Offset: 0x00158C1C
		[__DynamicallyInvokable]
		public char CharUnknownLow
		{
			[__DynamicallyInvokable]
			get
			{
				return this.charUnknownLow;
			}
		}

		// Token: 0x170011A5 RID: 4517
		// (get) Token: 0x060066D5 RID: 26325 RVA: 0x0015AA24 File Offset: 0x00158C24
		[__DynamicallyInvokable]
		public int Index
		{
			[__DynamicallyInvokable]
			get
			{
				return this.index;
			}
		}

		// Token: 0x060066D6 RID: 26326 RVA: 0x0015AA2C File Offset: 0x00158C2C
		[__DynamicallyInvokable]
		public bool IsUnknownSurrogate()
		{
			return this.charUnknownHigh > '\0';
		}

		// Token: 0x04002DA7 RID: 11687
		private char charUnknown;

		// Token: 0x04002DA8 RID: 11688
		private char charUnknownHigh;

		// Token: 0x04002DA9 RID: 11689
		private char charUnknownLow;

		// Token: 0x04002DAA RID: 11690
		private int index;
	}
}
