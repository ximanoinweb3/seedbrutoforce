using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200090E RID: 2318
	[AttributeUsage(AttributeTargets.Interface, Inherited = false)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public sealed class ComEventInterfaceAttribute : Attribute
	{
		// Token: 0x06005F29 RID: 24361 RVA: 0x0014743C File Offset: 0x0014563C
		[__DynamicallyInvokable]
		public ComEventInterfaceAttribute(Type SourceInterface, Type EventProvider)
		{
			this._SourceInterface = SourceInterface;
			this._EventProvider = EventProvider;
		}

		// Token: 0x170010D3 RID: 4307
		// (get) Token: 0x06005F2A RID: 24362 RVA: 0x00147452 File Offset: 0x00145652
		[__DynamicallyInvokable]
		public Type SourceInterface
		{
			[__DynamicallyInvokable]
			get
			{
				return this._SourceInterface;
			}
		}

		// Token: 0x170010D4 RID: 4308
		// (get) Token: 0x06005F2B RID: 24363 RVA: 0x0014745A File Offset: 0x0014565A
		[__DynamicallyInvokable]
		public Type EventProvider
		{
			[__DynamicallyInvokable]
			get
			{
				return this._EventProvider;
			}
		}

		// Token: 0x04002A6B RID: 10859
		internal Type _SourceInterface;

		// Token: 0x04002A6C RID: 10860
		internal Type _EventProvider;
	}
}
