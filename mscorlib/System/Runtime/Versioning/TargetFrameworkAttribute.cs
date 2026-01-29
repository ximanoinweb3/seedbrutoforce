using System;

namespace System.Runtime.Versioning
{
	// Token: 0x020006F7 RID: 1783
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = false, Inherited = false)]
	[__DynamicallyInvokable]
	public sealed class TargetFrameworkAttribute : Attribute
	{
		// Token: 0x06005039 RID: 20537 RVA: 0x0011A57D File Offset: 0x0011877D
		[__DynamicallyInvokable]
		public TargetFrameworkAttribute(string frameworkName)
		{
			if (frameworkName == null)
			{
				throw new ArgumentNullException("frameworkName");
			}
			this._frameworkName = frameworkName;
		}

		// Token: 0x17000D56 RID: 3414
		// (get) Token: 0x0600503A RID: 20538 RVA: 0x0011A59A File Offset: 0x0011879A
		[__DynamicallyInvokable]
		public string FrameworkName
		{
			[__DynamicallyInvokable]
			get
			{
				return this._frameworkName;
			}
		}

		// Token: 0x17000D57 RID: 3415
		// (get) Token: 0x0600503B RID: 20539 RVA: 0x0011A5A2 File Offset: 0x001187A2
		// (set) Token: 0x0600503C RID: 20540 RVA: 0x0011A5AA File Offset: 0x001187AA
		[__DynamicallyInvokable]
		public string FrameworkDisplayName
		{
			[__DynamicallyInvokable]
			get
			{
				return this._frameworkDisplayName;
			}
			[__DynamicallyInvokable]
			set
			{
				this._frameworkDisplayName = value;
			}
		}

		// Token: 0x04002368 RID: 9064
		private string _frameworkName;

		// Token: 0x04002369 RID: 9065
		private string _frameworkDisplayName;
	}
}
