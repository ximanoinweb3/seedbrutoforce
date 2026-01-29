using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008E7 RID: 2279
	[AttributeUsage(AttributeTargets.Interface, Inherited = false)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public sealed class InterfaceTypeAttribute : Attribute
	{
		// Token: 0x06005ECE RID: 24270 RVA: 0x00146B9E File Offset: 0x00144D9E
		[__DynamicallyInvokable]
		public InterfaceTypeAttribute(ComInterfaceType interfaceType)
		{
			this._val = interfaceType;
		}

		// Token: 0x06005ECF RID: 24271 RVA: 0x00146BAD File Offset: 0x00144DAD
		[__DynamicallyInvokable]
		public InterfaceTypeAttribute(short interfaceType)
		{
			this._val = (ComInterfaceType)interfaceType;
		}

		// Token: 0x170010BB RID: 4283
		// (get) Token: 0x06005ED0 RID: 24272 RVA: 0x00146BBC File Offset: 0x00144DBC
		[__DynamicallyInvokable]
		public ComInterfaceType Value
		{
			[__DynamicallyInvokable]
			get
			{
				return this._val;
			}
		}

		// Token: 0x040029AF RID: 10671
		internal ComInterfaceType _val;
	}
}
