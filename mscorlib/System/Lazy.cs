using System;
using System.Diagnostics;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Threading;

namespace System
{
	// Token: 0x020000F8 RID: 248
	[ComVisible(false)]
	[DebuggerTypeProxy(typeof(System_LazyDebugView<>))]
	[DebuggerDisplay("ThreadSafetyMode={Mode}, IsValueCreated={IsValueCreated}, IsValueFaulted={IsValueFaulted}, Value={ValueForDebugDisplay}")]
	[__DynamicallyInvokable]
	[HostProtection(SecurityAction.LinkDemand, Synchronization = true, ExternalThreading = true)]
	[Serializable]
	public class Lazy<T>
	{
		// Token: 0x06000F11 RID: 3857 RVA: 0x0002EE39 File Offset: 0x0002D039
		[__DynamicallyInvokable]
		public Lazy() : this(LazyThreadSafetyMode.ExecutionAndPublication)
		{
		}

		// Token: 0x06000F12 RID: 3858 RVA: 0x0002EE42 File Offset: 0x0002D042
		[__DynamicallyInvokable]
		public Lazy(Func<T> valueFactory) : this(valueFactory, LazyThreadSafetyMode.ExecutionAndPublication)
		{
		}

		// Token: 0x06000F13 RID: 3859 RVA: 0x0002EE4C File Offset: 0x0002D04C
		[__DynamicallyInvokable]
		public Lazy(bool isThreadSafe) : this(isThreadSafe ? LazyThreadSafetyMode.ExecutionAndPublication : LazyThreadSafetyMode.None)
		{
		}

		// Token: 0x06000F14 RID: 3860 RVA: 0x0002EE5B File Offset: 0x0002D05B
		[__DynamicallyInvokable]
		public Lazy(LazyThreadSafetyMode mode)
		{
			this.m_threadSafeObj = Lazy<!0>.GetObjectFromMode(mode);
		}

		// Token: 0x06000F15 RID: 3861 RVA: 0x0002EE6F File Offset: 0x0002D06F
		[__DynamicallyInvokable]
		public Lazy(Func<T> valueFactory, bool isThreadSafe) : this(valueFactory, isThreadSafe ? LazyThreadSafetyMode.ExecutionAndPublication : LazyThreadSafetyMode.None)
		{
		}

		// Token: 0x06000F16 RID: 3862 RVA: 0x0002EE7F File Offset: 0x0002D07F
		[__DynamicallyInvokable]
		public Lazy(Func<T> valueFactory, LazyThreadSafetyMode mode)
		{
			if (valueFactory == null)
			{
				throw new ArgumentNullException("valueFactory");
			}
			this.m_threadSafeObj = Lazy<!0>.GetObjectFromMode(mode);
			this.m_valueFactory = valueFactory;
		}

		// Token: 0x06000F17 RID: 3863 RVA: 0x0002EEA8 File Offset: 0x0002D0A8
		private static object GetObjectFromMode(LazyThreadSafetyMode mode)
		{
			if (mode == LazyThreadSafetyMode.ExecutionAndPublication)
			{
				return new object();
			}
			if (mode == LazyThreadSafetyMode.PublicationOnly)
			{
				return LazyHelpers.PUBLICATION_ONLY_SENTINEL;
			}
			if (mode != LazyThreadSafetyMode.None)
			{
				throw new ArgumentOutOfRangeException("mode", Environment.GetResourceString("Lazy_ctor_ModeInvalid"));
			}
			return null;
		}

		// Token: 0x06000F18 RID: 3864 RVA: 0x0002EED8 File Offset: 0x0002D0D8
		[OnSerializing]
		private void OnSerializing(StreamingContext context)
		{
			T value = this.Value;
		}

		// Token: 0x06000F19 RID: 3865 RVA: 0x0002EEEC File Offset: 0x0002D0EC
		[__DynamicallyInvokable]
		public override string ToString()
		{
			if (!this.IsValueCreated)
			{
				return Environment.GetResourceString("Lazy_ToString_ValueNotCreated");
			}
			T value = this.Value;
			return value.ToString();
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000F1A RID: 3866 RVA: 0x0002EF20 File Offset: 0x0002D120
		internal T ValueForDebugDisplay
		{
			get
			{
				if (!this.IsValueCreated)
				{
					return default(!0);
				}
				return ((Lazy<!0>.Boxed)this.m_boxed).m_value;
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000F1B RID: 3867 RVA: 0x0002EF4F File Offset: 0x0002D14F
		internal LazyThreadSafetyMode Mode
		{
			get
			{
				if (this.m_threadSafeObj == null)
				{
					return LazyThreadSafetyMode.None;
				}
				if (this.m_threadSafeObj == LazyHelpers.PUBLICATION_ONLY_SENTINEL)
				{
					return LazyThreadSafetyMode.PublicationOnly;
				}
				return LazyThreadSafetyMode.ExecutionAndPublication;
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000F1C RID: 3868 RVA: 0x0002EF6B File Offset: 0x0002D16B
		internal bool IsValueFaulted
		{
			get
			{
				return this.m_boxed is Lazy<!0>.LazyInternalExceptionHolder;
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000F1D RID: 3869 RVA: 0x0002EF7B File Offset: 0x0002D17B
		[__DynamicallyInvokable]
		public bool IsValueCreated
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_boxed != null && this.m_boxed is Lazy<!0>.Boxed;
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000F1E RID: 3870 RVA: 0x0002EF98 File Offset: 0x0002D198
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[__DynamicallyInvokable]
		public T Value
		{
			[__DynamicallyInvokable]
			get
			{
				if (this.m_boxed != null)
				{
					Lazy<T>.Boxed boxed = this.m_boxed as Lazy<!0>.Boxed;
					if (boxed != null)
					{
						return boxed.m_value;
					}
					Lazy<T>.LazyInternalExceptionHolder lazyInternalExceptionHolder = this.m_boxed as Lazy<!0>.LazyInternalExceptionHolder;
					lazyInternalExceptionHolder.m_edi.Throw();
				}
				Debugger.NotifyOfCrossThreadDependency();
				return this.LazyInitValue();
			}
		}

		// Token: 0x06000F1F RID: 3871 RVA: 0x0002EFE8 File Offset: 0x0002D1E8
		private T LazyInitValue()
		{
			Lazy<T>.Boxed boxed = null;
			LazyThreadSafetyMode mode = this.Mode;
			if (mode == LazyThreadSafetyMode.None)
			{
				boxed = this.CreateValue();
				this.m_boxed = boxed;
			}
			else if (mode == LazyThreadSafetyMode.PublicationOnly)
			{
				boxed = this.CreateValue();
				if (boxed == null || Interlocked.CompareExchange(ref this.m_boxed, boxed, null) != null)
				{
					boxed = (Lazy<!0>.Boxed)this.m_boxed;
				}
				else
				{
					this.m_valueFactory = Lazy<!0>.ALREADY_INVOKED_SENTINEL;
				}
			}
			else
			{
				object obj = Volatile.Read<object>(ref this.m_threadSafeObj);
				bool flag = false;
				try
				{
					if (obj != Lazy<!0>.ALREADY_INVOKED_SENTINEL)
					{
						Monitor.Enter(obj, ref flag);
					}
					if (this.m_boxed == null)
					{
						boxed = this.CreateValue();
						this.m_boxed = boxed;
						Volatile.Write<object>(ref this.m_threadSafeObj, Lazy<!0>.ALREADY_INVOKED_SENTINEL);
					}
					else
					{
						boxed = (this.m_boxed as Lazy<!0>.Boxed);
						if (boxed == null)
						{
							Lazy<T>.LazyInternalExceptionHolder lazyInternalExceptionHolder = this.m_boxed as Lazy<!0>.LazyInternalExceptionHolder;
							lazyInternalExceptionHolder.m_edi.Throw();
						}
					}
				}
				finally
				{
					if (flag)
					{
						Monitor.Exit(obj);
					}
				}
			}
			return boxed.m_value;
		}

		// Token: 0x06000F20 RID: 3872 RVA: 0x0002F0E0 File Offset: 0x0002D2E0
		private Lazy<T>.Boxed CreateValue()
		{
			Lazy<T>.Boxed result = null;
			LazyThreadSafetyMode mode = this.Mode;
			if (this.m_valueFactory != null)
			{
				try
				{
					if (mode != LazyThreadSafetyMode.PublicationOnly && this.m_valueFactory == Lazy<!0>.ALREADY_INVOKED_SENTINEL)
					{
						throw new InvalidOperationException(Environment.GetResourceString("Lazy_Value_RecursiveCallsToValue"));
					}
					Func<T> valueFactory = this.m_valueFactory;
					if (mode != LazyThreadSafetyMode.PublicationOnly)
					{
						this.m_valueFactory = Lazy<!0>.ALREADY_INVOKED_SENTINEL;
					}
					else if (valueFactory == Lazy<!0>.ALREADY_INVOKED_SENTINEL)
					{
						return null;
					}
					return new Lazy<!0>.Boxed(valueFactory());
				}
				catch (Exception ex)
				{
					if (mode != LazyThreadSafetyMode.PublicationOnly)
					{
						this.m_boxed = new Lazy<!0>.LazyInternalExceptionHolder(ex);
					}
					throw;
				}
			}
			try
			{
				result = new Lazy<!0>.Boxed((!0)((object)Activator.CreateInstance(typeof(!0))));
			}
			catch (MissingMethodException)
			{
				Exception ex2 = new MissingMemberException(Environment.GetResourceString("Lazy_CreateValue_NoParameterlessCtorForT"));
				if (mode != LazyThreadSafetyMode.PublicationOnly)
				{
					this.m_boxed = new Lazy<!0>.LazyInternalExceptionHolder(ex2);
				}
				throw ex2;
			}
			return result;
		}

		// Token: 0x0400059A RID: 1434
		private static readonly Func<T> ALREADY_INVOKED_SENTINEL = () => default(!0);

		// Token: 0x0400059B RID: 1435
		private object m_boxed;

		// Token: 0x0400059C RID: 1436
		[NonSerialized]
		private Func<T> m_valueFactory;

		// Token: 0x0400059D RID: 1437
		[NonSerialized]
		private object m_threadSafeObj;

		// Token: 0x02000AC0 RID: 2752
		[Serializable]
		private class Boxed
		{
			// Token: 0x060068E1 RID: 26849 RVA: 0x001688E3 File Offset: 0x00166AE3
			internal Boxed(T value)
			{
				this.m_value = value;
			}

			// Token: 0x040030D4 RID: 12500
			internal T m_value;
		}

		// Token: 0x02000AC1 RID: 2753
		private class LazyInternalExceptionHolder
		{
			// Token: 0x060068E2 RID: 26850 RVA: 0x001688F2 File Offset: 0x00166AF2
			internal LazyInternalExceptionHolder(Exception ex)
			{
				this.m_edi = ExceptionDispatchInfo.Capture(ex);
			}

			// Token: 0x040030D5 RID: 12501
			internal ExceptionDispatchInfo m_edi;
		}
	}
}
