using System;

namespace System
{
	// Token: 0x020000F2 RID: 242
	[__DynamicallyInvokable]
	public interface IObservable<out T>
	{
		// Token: 0x06000F03 RID: 3843
		[__DynamicallyInvokable]
		IDisposable Subscribe(IObserver<T> observer);
	}
}
