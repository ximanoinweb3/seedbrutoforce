using System;
using System.Security;

namespace System.Threading
{
	// Token: 0x020004B8 RID: 1208
	[__DynamicallyInvokable]
	public sealed class AsyncLocal<T> : IAsyncLocal
	{
		// Token: 0x06003A4F RID: 14927 RVA: 0x000DD99F File Offset: 0x000DBB9F
		[__DynamicallyInvokable]
		public AsyncLocal()
		{
		}

		// Token: 0x06003A50 RID: 14928 RVA: 0x000DD9A7 File Offset: 0x000DBBA7
		[SecurityCritical]
		[__DynamicallyInvokable]
		public AsyncLocal(Action<AsyncLocalValueChangedArgs<T>> valueChangedHandler)
		{
			this.m_valueChangedHandler = valueChangedHandler;
		}

		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x06003A51 RID: 14929 RVA: 0x000DD9B8 File Offset: 0x000DBBB8
		// (set) Token: 0x06003A52 RID: 14930 RVA: 0x000DD9DF File Offset: 0x000DBBDF
		[__DynamicallyInvokable]
		public T Value
		{
			[SecuritySafeCritical]
			[__DynamicallyInvokable]
			get
			{
				object localValue = ExecutionContext.GetLocalValue(this);
				if (localValue != null)
				{
					return (!0)((object)localValue);
				}
				return default(!0);
			}
			[SecuritySafeCritical]
			[__DynamicallyInvokable]
			set
			{
				ExecutionContext.SetLocalValue(this, value, this.m_valueChangedHandler != null);
			}
		}

		// Token: 0x06003A53 RID: 14931 RVA: 0x000DD9F8 File Offset: 0x000DBBF8
		[SecurityCritical]
		void IAsyncLocal.OnValueChanged(object previousValueObj, object currentValueObj, bool contextChanged)
		{
			T previousValue = (previousValueObj == null) ? default(!0) : ((!0)((object)previousValueObj));
			T currentValue = (currentValueObj == null) ? default(!0) : ((!0)((object)currentValueObj));
			this.m_valueChangedHandler(new AsyncLocalValueChangedArgs<!0>(previousValue, currentValue, contextChanged));
		}

		// Token: 0x040018AB RID: 6315
		[SecurityCritical]
		private readonly Action<AsyncLocalValueChangedArgs<T>> m_valueChangedHandler;
	}
}
