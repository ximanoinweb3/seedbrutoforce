using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x020008B5 RID: 2229
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = false)]
	[__DynamicallyInvokable]
	[Serializable]
	public sealed class ReferenceAssemblyAttribute : Attribute
	{
		// Token: 0x06005CB5 RID: 23733 RVA: 0x00144F6A File Offset: 0x0014316A
		[__DynamicallyInvokable]
		public ReferenceAssemblyAttribute()
		{
		}

		// Token: 0x06005CB6 RID: 23734 RVA: 0x00144F72 File Offset: 0x00143172
		[__DynamicallyInvokable]
		public ReferenceAssemblyAttribute(string description)
		{
			this._description = description;
		}

		// Token: 0x17001008 RID: 4104
		// (get) Token: 0x06005CB7 RID: 23735 RVA: 0x00144F81 File Offset: 0x00143181
		[__DynamicallyInvokable]
		public string Description
		{
			[__DynamicallyInvokable]
			get
			{
				return this._description;
			}
		}

		// Token: 0x04002980 RID: 10624
		private string _description;
	}
}
