using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200090A RID: 2314
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue, Inherited = false)]
	[ComVisible(true)]
	public sealed class ComAliasNameAttribute : Attribute
	{
		// Token: 0x06005F20 RID: 24352 RVA: 0x001473D1 File Offset: 0x001455D1
		public ComAliasNameAttribute(string alias)
		{
			this._val = alias;
		}

		// Token: 0x170010CE RID: 4302
		// (get) Token: 0x06005F21 RID: 24353 RVA: 0x001473E0 File Offset: 0x001455E0
		public string Value
		{
			get
			{
				return this._val;
			}
		}

		// Token: 0x04002A66 RID: 10854
		internal string _val;
	}
}
