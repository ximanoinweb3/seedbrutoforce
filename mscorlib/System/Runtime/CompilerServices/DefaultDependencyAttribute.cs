using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000897 RID: 2199
	[AttributeUsage(AttributeTargets.Assembly)]
	[Serializable]
	public sealed class DefaultDependencyAttribute : Attribute
	{
		// Token: 0x06005C94 RID: 23700 RVA: 0x00144DD3 File Offset: 0x00142FD3
		public DefaultDependencyAttribute(LoadHint loadHintArgument)
		{
			this.loadHint = loadHintArgument;
		}

		// Token: 0x17001003 RID: 4099
		// (get) Token: 0x06005C95 RID: 23701 RVA: 0x00144DE2 File Offset: 0x00142FE2
		public LoadHint LoadHint
		{
			get
			{
				return this.loadHint;
			}
		}

		// Token: 0x04002975 RID: 10613
		private LoadHint loadHint;
	}
}
