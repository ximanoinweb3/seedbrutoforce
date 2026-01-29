using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x020008B6 RID: 2230
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false, AllowMultiple = false)]
	[__DynamicallyInvokable]
	[Serializable]
	public sealed class RuntimeCompatibilityAttribute : Attribute
	{
		// Token: 0x06005CB8 RID: 23736 RVA: 0x00144F89 File Offset: 0x00143189
		[__DynamicallyInvokable]
		public RuntimeCompatibilityAttribute()
		{
		}

		// Token: 0x17001009 RID: 4105
		// (get) Token: 0x06005CB9 RID: 23737 RVA: 0x00144F91 File Offset: 0x00143191
		// (set) Token: 0x06005CBA RID: 23738 RVA: 0x00144F99 File Offset: 0x00143199
		[__DynamicallyInvokable]
		public bool WrapNonExceptionThrows
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_wrapNonExceptionThrows;
			}
			[__DynamicallyInvokable]
			set
			{
				this.m_wrapNonExceptionThrows = value;
			}
		}

		// Token: 0x04002981 RID: 10625
		private bool m_wrapNonExceptionThrows;
	}
}
