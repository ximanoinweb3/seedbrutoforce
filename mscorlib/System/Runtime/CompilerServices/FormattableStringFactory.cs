using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x020008CE RID: 2254
	[__DynamicallyInvokable]
	public static class FormattableStringFactory
	{
		// Token: 0x06005D27 RID: 23847 RVA: 0x00146A32 File Offset: 0x00144C32
		[__DynamicallyInvokable]
		public static FormattableString Create(string format, params object[] arguments)
		{
			if (format == null)
			{
				throw new ArgumentNullException("format");
			}
			if (arguments == null)
			{
				throw new ArgumentNullException("arguments");
			}
			return new FormattableStringFactory.ConcreteFormattableString(format, arguments);
		}

		// Token: 0x02000C5F RID: 3167
		private sealed class ConcreteFormattableString : FormattableString
		{
			// Token: 0x06006FD5 RID: 28629 RVA: 0x001806C4 File Offset: 0x0017E8C4
			internal ConcreteFormattableString(string format, object[] arguments)
			{
				this._format = format;
				this._arguments = arguments;
			}

			// Token: 0x17001348 RID: 4936
			// (get) Token: 0x06006FD6 RID: 28630 RVA: 0x001806DA File Offset: 0x0017E8DA
			public override string Format
			{
				get
				{
					return this._format;
				}
			}

			// Token: 0x06006FD7 RID: 28631 RVA: 0x001806E2 File Offset: 0x0017E8E2
			public override object[] GetArguments()
			{
				return this._arguments;
			}

			// Token: 0x17001349 RID: 4937
			// (get) Token: 0x06006FD8 RID: 28632 RVA: 0x001806EA File Offset: 0x0017E8EA
			public override int ArgumentCount
			{
				get
				{
					return this._arguments.Length;
				}
			}

			// Token: 0x06006FD9 RID: 28633 RVA: 0x001806F4 File Offset: 0x0017E8F4
			public override object GetArgument(int index)
			{
				return this._arguments[index];
			}

			// Token: 0x06006FDA RID: 28634 RVA: 0x001806FE File Offset: 0x0017E8FE
			public override string ToString(IFormatProvider formatProvider)
			{
				return string.Format(formatProvider, this._format, this._arguments);
			}

			// Token: 0x0400375E RID: 14174
			private readonly string _format;

			// Token: 0x0400375F RID: 14175
			private readonly object[] _arguments;
		}
	}
}
