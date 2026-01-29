using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200090D RID: 2317
	[AttributeUsage(AttributeTargets.Interface, Inherited = false)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public sealed class CoClassAttribute : Attribute
	{
		// Token: 0x06005F27 RID: 24359 RVA: 0x00147425 File Offset: 0x00145625
		[__DynamicallyInvokable]
		public CoClassAttribute(Type coClass)
		{
			this._CoClass = coClass;
		}

		// Token: 0x170010D2 RID: 4306
		// (get) Token: 0x06005F28 RID: 24360 RVA: 0x00147434 File Offset: 0x00145634
		[__DynamicallyInvokable]
		public Type CoClass
		{
			[__DynamicallyInvokable]
			get
			{
				return this._CoClass;
			}
		}

		// Token: 0x04002A6A RID: 10858
		internal Type _CoClass;
	}
}
