using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008FB RID: 2299
	[AttributeUsage(AttributeTargets.Field, Inherited = false)]
	[ComVisible(true)]
	public sealed class TypeLibVarAttribute : Attribute
	{
		// Token: 0x06005EF2 RID: 24306 RVA: 0x00146E05 File Offset: 0x00145005
		public TypeLibVarAttribute(TypeLibVarFlags flags)
		{
			this._val = flags;
		}

		// Token: 0x06005EF3 RID: 24307 RVA: 0x00146E14 File Offset: 0x00145014
		public TypeLibVarAttribute(short flags)
		{
			this._val = (TypeLibVarFlags)flags;
		}

		// Token: 0x170010C7 RID: 4295
		// (get) Token: 0x06005EF4 RID: 24308 RVA: 0x00146E23 File Offset: 0x00145023
		public TypeLibVarFlags Value
		{
			get
			{
				return this._val;
			}
		}

		// Token: 0x040029EE RID: 10734
		internal TypeLibVarFlags _val;
	}
}
