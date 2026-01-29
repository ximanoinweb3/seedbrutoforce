using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008F3 RID: 2291
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class, Inherited = false)]
	[Obsolete("This attribute is deprecated and will be removed in a future version.", false)]
	[ComVisible(true)]
	public sealed class IDispatchImplAttribute : Attribute
	{
		// Token: 0x06005EE2 RID: 24290 RVA: 0x00146C89 File Offset: 0x00144E89
		public IDispatchImplAttribute(IDispatchImplType implType)
		{
			this._val = implType;
		}

		// Token: 0x06005EE3 RID: 24291 RVA: 0x00146C98 File Offset: 0x00144E98
		public IDispatchImplAttribute(short implType)
		{
			this._val = (IDispatchImplType)implType;
		}

		// Token: 0x170010C3 RID: 4291
		// (get) Token: 0x06005EE4 RID: 24292 RVA: 0x00146CA7 File Offset: 0x00144EA7
		public IDispatchImplType Value
		{
			get
			{
				return this._val;
			}
		}

		// Token: 0x040029BF RID: 10687
		internal IDispatchImplType _val;
	}
}
