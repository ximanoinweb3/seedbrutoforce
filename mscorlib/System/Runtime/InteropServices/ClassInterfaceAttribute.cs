using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008EA RID: 2282
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class, Inherited = false)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public sealed class ClassInterfaceAttribute : Attribute
	{
		// Token: 0x06005ED3 RID: 24275 RVA: 0x00146BDB File Offset: 0x00144DDB
		[__DynamicallyInvokable]
		public ClassInterfaceAttribute(ClassInterfaceType classInterfaceType)
		{
			this._val = classInterfaceType;
		}

		// Token: 0x06005ED4 RID: 24276 RVA: 0x00146BEA File Offset: 0x00144DEA
		[__DynamicallyInvokable]
		public ClassInterfaceAttribute(short classInterfaceType)
		{
			this._val = (ClassInterfaceType)classInterfaceType;
		}

		// Token: 0x170010BD RID: 4285
		// (get) Token: 0x06005ED5 RID: 24277 RVA: 0x00146BF9 File Offset: 0x00144DF9
		[__DynamicallyInvokable]
		public ClassInterfaceType Value
		{
			[__DynamicallyInvokable]
			get
			{
				return this._val;
			}
		}

		// Token: 0x040029B5 RID: 10677
		internal ClassInterfaceType _val;
	}
}
