using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000892 RID: 2194
	[AttributeUsage(AttributeTargets.Constructor | AttributeTargets.Method, Inherited = false)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public sealed class MethodImplAttribute : Attribute
	{
		// Token: 0x06005C8B RID: 23691 RVA: 0x00144D5C File Offset: 0x00142F5C
		internal MethodImplAttribute(MethodImplAttributes methodImplAttributes)
		{
			MethodImplOptions methodImplOptions = MethodImplOptions.Unmanaged | MethodImplOptions.ForwardRef | MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall | MethodImplOptions.Synchronized | MethodImplOptions.NoInlining | MethodImplOptions.AggressiveInlining | MethodImplOptions.NoOptimization | MethodImplOptions.SecurityMitigations;
			this._val = (MethodImplOptions)(methodImplAttributes & (MethodImplAttributes)methodImplOptions);
		}

		// Token: 0x06005C8C RID: 23692 RVA: 0x00144D7E File Offset: 0x00142F7E
		[__DynamicallyInvokable]
		public MethodImplAttribute(MethodImplOptions methodImplOptions)
		{
			this._val = methodImplOptions;
		}

		// Token: 0x06005C8D RID: 23693 RVA: 0x00144D8D File Offset: 0x00142F8D
		public MethodImplAttribute(short value)
		{
			this._val = (MethodImplOptions)value;
		}

		// Token: 0x06005C8E RID: 23694 RVA: 0x00144D9C File Offset: 0x00142F9C
		public MethodImplAttribute()
		{
		}

		// Token: 0x17001001 RID: 4097
		// (get) Token: 0x06005C8F RID: 23695 RVA: 0x00144DA4 File Offset: 0x00142FA4
		[__DynamicallyInvokable]
		public MethodImplOptions Value
		{
			[__DynamicallyInvokable]
			get
			{
				return this._val;
			}
		}

		// Token: 0x0400296E RID: 10606
		internal MethodImplOptions _val;

		// Token: 0x0400296F RID: 10607
		public MethodCodeType MethodCodeType;
	}
}
