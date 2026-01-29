using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008F9 RID: 2297
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface, Inherited = false)]
	[ComVisible(true)]
	public sealed class TypeLibTypeAttribute : Attribute
	{
		// Token: 0x06005EEC RID: 24300 RVA: 0x00146DB9 File Offset: 0x00144FB9
		public TypeLibTypeAttribute(TypeLibTypeFlags flags)
		{
			this._val = flags;
		}

		// Token: 0x06005EED RID: 24301 RVA: 0x00146DC8 File Offset: 0x00144FC8
		public TypeLibTypeAttribute(short flags)
		{
			this._val = (TypeLibTypeFlags)flags;
		}

		// Token: 0x170010C5 RID: 4293
		// (get) Token: 0x06005EEE RID: 24302 RVA: 0x00146DD7 File Offset: 0x00144FD7
		public TypeLibTypeFlags Value
		{
			get
			{
				return this._val;
			}
		}

		// Token: 0x040029EC RID: 10732
		internal TypeLibTypeFlags _val;
	}
}
