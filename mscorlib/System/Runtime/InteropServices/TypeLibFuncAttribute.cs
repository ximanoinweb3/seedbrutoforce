using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008FA RID: 2298
	[AttributeUsage(AttributeTargets.Method, Inherited = false)]
	[ComVisible(true)]
	public sealed class TypeLibFuncAttribute : Attribute
	{
		// Token: 0x06005EEF RID: 24303 RVA: 0x00146DDF File Offset: 0x00144FDF
		public TypeLibFuncAttribute(TypeLibFuncFlags flags)
		{
			this._val = flags;
		}

		// Token: 0x06005EF0 RID: 24304 RVA: 0x00146DEE File Offset: 0x00144FEE
		public TypeLibFuncAttribute(short flags)
		{
			this._val = (TypeLibFuncFlags)flags;
		}

		// Token: 0x170010C6 RID: 4294
		// (get) Token: 0x06005EF1 RID: 24305 RVA: 0x00146DFD File Offset: 0x00144FFD
		public TypeLibFuncFlags Value
		{
			get
			{
				return this._val;
			}
		}

		// Token: 0x040029ED RID: 10733
		internal TypeLibFuncFlags _val;
	}
}
