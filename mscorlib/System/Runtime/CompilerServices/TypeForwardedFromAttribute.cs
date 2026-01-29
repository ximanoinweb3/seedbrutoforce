using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x020008B4 RID: 2228
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface | AttributeTargets.Delegate, Inherited = false, AllowMultiple = false)]
	[__DynamicallyInvokable]
	public sealed class TypeForwardedFromAttribute : Attribute
	{
		// Token: 0x06005CB2 RID: 23730 RVA: 0x00144F38 File Offset: 0x00143138
		private TypeForwardedFromAttribute()
		{
		}

		// Token: 0x06005CB3 RID: 23731 RVA: 0x00144F40 File Offset: 0x00143140
		[__DynamicallyInvokable]
		public TypeForwardedFromAttribute(string assemblyFullName)
		{
			if (string.IsNullOrEmpty(assemblyFullName))
			{
				throw new ArgumentNullException("assemblyFullName");
			}
			this.assemblyFullName = assemblyFullName;
		}

		// Token: 0x17001007 RID: 4103
		// (get) Token: 0x06005CB4 RID: 23732 RVA: 0x00144F62 File Offset: 0x00143162
		[__DynamicallyInvokable]
		public string AssemblyFullName
		{
			[__DynamicallyInvokable]
			get
			{
				return this.assemblyFullName;
			}
		}

		// Token: 0x0400297F RID: 10623
		private string assemblyFullName;
	}
}
