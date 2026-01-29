using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000900 RID: 2304
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface | AttributeTargets.Delegate, Inherited = false)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public sealed class GuidAttribute : Attribute
	{
		// Token: 0x06005F01 RID: 24321 RVA: 0x00146FD2 File Offset: 0x001451D2
		[__DynamicallyInvokable]
		public GuidAttribute(string guid)
		{
			this._val = guid;
		}

		// Token: 0x170010C9 RID: 4297
		// (get) Token: 0x06005F02 RID: 24322 RVA: 0x00146FE1 File Offset: 0x001451E1
		[__DynamicallyInvokable]
		public string Value
		{
			[__DynamicallyInvokable]
			get
			{
				return this._val;
			}
		}

		// Token: 0x04002A4D RID: 10829
		internal string _val;
	}
}
