using System;

namespace System.Threading
{
	// Token: 0x020004BA RID: 1210
	[__DynamicallyInvokable]
	public struct AsyncLocalValueChangedArgs<T>
	{
		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x06003A55 RID: 14933 RVA: 0x000DDA42 File Offset: 0x000DBC42
		// (set) Token: 0x06003A56 RID: 14934 RVA: 0x000DDA4A File Offset: 0x000DBC4A
		[__DynamicallyInvokable]
		public T PreviousValue { [__DynamicallyInvokable] get; private set; }

		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x06003A57 RID: 14935 RVA: 0x000DDA53 File Offset: 0x000DBC53
		// (set) Token: 0x06003A58 RID: 14936 RVA: 0x000DDA5B File Offset: 0x000DBC5B
		[__DynamicallyInvokable]
		public T CurrentValue { [__DynamicallyInvokable] get; private set; }

		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x06003A59 RID: 14937 RVA: 0x000DDA64 File Offset: 0x000DBC64
		// (set) Token: 0x06003A5A RID: 14938 RVA: 0x000DDA6C File Offset: 0x000DBC6C
		[__DynamicallyInvokable]
		public bool ThreadContextChanged { [__DynamicallyInvokable] get; private set; }

		// Token: 0x06003A5B RID: 14939 RVA: 0x000DDA75 File Offset: 0x000DBC75
		internal AsyncLocalValueChangedArgs(T previousValue, T currentValue, bool contextChanged)
		{
			this = default(AsyncLocalValueChangedArgs<!0>);
			this.PreviousValue = previousValue;
			this.CurrentValue = currentValue;
			this.ThreadContextChanged = contextChanged;
		}
	}
}
