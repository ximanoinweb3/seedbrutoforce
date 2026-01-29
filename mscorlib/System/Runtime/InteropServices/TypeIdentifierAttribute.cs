using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008E3 RID: 2275
	[AttributeUsage(AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface | AttributeTargets.Delegate, AllowMultiple = false, Inherited = false)]
	[ComVisible(false)]
	[__DynamicallyInvokable]
	public sealed class TypeIdentifierAttribute : Attribute
	{
		// Token: 0x06005EC7 RID: 24263 RVA: 0x00146B51 File Offset: 0x00144D51
		[__DynamicallyInvokable]
		public TypeIdentifierAttribute()
		{
		}

		// Token: 0x06005EC8 RID: 24264 RVA: 0x00146B59 File Offset: 0x00144D59
		[__DynamicallyInvokable]
		public TypeIdentifierAttribute(string scope, string identifier)
		{
			this.Scope_ = scope;
			this.Identifier_ = identifier;
		}

		// Token: 0x170010B8 RID: 4280
		// (get) Token: 0x06005EC9 RID: 24265 RVA: 0x00146B6F File Offset: 0x00144D6F
		[__DynamicallyInvokable]
		public string Scope
		{
			[__DynamicallyInvokable]
			get
			{
				return this.Scope_;
			}
		}

		// Token: 0x170010B9 RID: 4281
		// (get) Token: 0x06005ECA RID: 24266 RVA: 0x00146B77 File Offset: 0x00144D77
		[__DynamicallyInvokable]
		public string Identifier
		{
			[__DynamicallyInvokable]
			get
			{
				return this.Identifier_;
			}
		}

		// Token: 0x040029A7 RID: 10663
		internal string Scope_;

		// Token: 0x040029A8 RID: 10664
		internal string Identifier_;
	}
}
