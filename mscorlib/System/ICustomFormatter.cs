using System;
using System.Runtime.InteropServices;

namespace System
{
	// Token: 0x020000ED RID: 237
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public interface ICustomFormatter
	{
		// Token: 0x06000EFB RID: 3835
		[__DynamicallyInvokable]
		string Format(string format, object arg, IFormatProvider formatProvider);
	}
}
