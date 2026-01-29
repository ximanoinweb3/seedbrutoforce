using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x0200088C RID: 2188
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true, Inherited = false)]
	[__DynamicallyInvokable]
	public sealed class InternalsVisibleToAttribute : Attribute
	{
		// Token: 0x06005C85 RID: 23685 RVA: 0x00144D1C File Offset: 0x00142F1C
		[__DynamicallyInvokable]
		public InternalsVisibleToAttribute(string assemblyName)
		{
			this._assemblyName = assemblyName;
		}

		// Token: 0x17000FFF RID: 4095
		// (get) Token: 0x06005C86 RID: 23686 RVA: 0x00144D32 File Offset: 0x00142F32
		[__DynamicallyInvokable]
		public string AssemblyName
		{
			[__DynamicallyInvokable]
			get
			{
				return this._assemblyName;
			}
		}

		// Token: 0x17001000 RID: 4096
		// (get) Token: 0x06005C87 RID: 23687 RVA: 0x00144D3A File Offset: 0x00142F3A
		// (set) Token: 0x06005C88 RID: 23688 RVA: 0x00144D42 File Offset: 0x00142F42
		public bool AllInternalsVisible
		{
			get
			{
				return this._allInternalsVisible;
			}
			set
			{
				this._allInternalsVisible = value;
			}
		}

		// Token: 0x0400295D RID: 10589
		private string _assemblyName;

		// Token: 0x0400295E RID: 10590
		private bool _allInternalsVisible = true;
	}
}
