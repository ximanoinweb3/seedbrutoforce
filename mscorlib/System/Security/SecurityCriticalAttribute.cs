using System;

namespace System.Security
{
	// Token: 0x020001C7 RID: 455
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Field | AttributeTargets.Interface | AttributeTargets.Delegate, AllowMultiple = false, Inherited = false)]
	[__DynamicallyInvokable]
	public sealed class SecurityCriticalAttribute : Attribute
	{
		// Token: 0x06001C1D RID: 7197 RVA: 0x00060E16 File Offset: 0x0005F016
		[__DynamicallyInvokable]
		public SecurityCriticalAttribute()
		{
		}

		// Token: 0x06001C1E RID: 7198 RVA: 0x00060E1E File Offset: 0x0005F01E
		public SecurityCriticalAttribute(SecurityCriticalScope scope)
		{
			this._val = scope;
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06001C1F RID: 7199 RVA: 0x00060E2D File Offset: 0x0005F02D
		[Obsolete("SecurityCriticalScope is only used for .NET 2.0 transparency compatibility.")]
		public SecurityCriticalScope Scope
		{
			get
			{
				return this._val;
			}
		}

		// Token: 0x040009C5 RID: 2501
		private SecurityCriticalScope _val;
	}
}
