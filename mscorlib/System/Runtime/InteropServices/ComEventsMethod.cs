using System;
using System.Reflection;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000981 RID: 2433
	internal class ComEventsMethod
	{
		// Token: 0x060061F1 RID: 25073 RVA: 0x0014D261 File Offset: 0x0014B461
		internal ComEventsMethod(int dispid)
		{
			this._delegateWrappers = null;
			this._dispid = dispid;
		}

		// Token: 0x060061F2 RID: 25074 RVA: 0x0014D277 File Offset: 0x0014B477
		internal static ComEventsMethod Find(ComEventsMethod methods, int dispid)
		{
			while (methods != null && methods._dispid != dispid)
			{
				methods = methods._next;
			}
			return methods;
		}

		// Token: 0x060061F3 RID: 25075 RVA: 0x0014D290 File Offset: 0x0014B490
		internal static ComEventsMethod Add(ComEventsMethod methods, ComEventsMethod method)
		{
			method._next = methods;
			return method;
		}

		// Token: 0x060061F4 RID: 25076 RVA: 0x0014D29C File Offset: 0x0014B49C
		internal static ComEventsMethod Remove(ComEventsMethod methods, ComEventsMethod method)
		{
			if (methods == method)
			{
				methods = methods._next;
			}
			else
			{
				ComEventsMethod comEventsMethod = methods;
				while (comEventsMethod != null && comEventsMethod._next != method)
				{
					comEventsMethod = comEventsMethod._next;
				}
				if (comEventsMethod != null)
				{
					comEventsMethod._next = method._next;
				}
			}
			return methods;
		}

		// Token: 0x17001108 RID: 4360
		// (get) Token: 0x060061F5 RID: 25077 RVA: 0x0014D2DE File Offset: 0x0014B4DE
		internal int DispId
		{
			get
			{
				return this._dispid;
			}
		}

		// Token: 0x17001109 RID: 4361
		// (get) Token: 0x060061F6 RID: 25078 RVA: 0x0014D2E6 File Offset: 0x0014B4E6
		internal bool Empty
		{
			get
			{
				return this._delegateWrappers == null || this._delegateWrappers.Length == 0;
			}
		}

		// Token: 0x060061F7 RID: 25079 RVA: 0x0014D2FC File Offset: 0x0014B4FC
		internal void AddDelegate(Delegate d)
		{
			int num = 0;
			if (this._delegateWrappers != null)
			{
				num = this._delegateWrappers.Length;
			}
			for (int i = 0; i < num; i++)
			{
				if (this._delegateWrappers[i].Delegate.GetType() == d.GetType())
				{
					this._delegateWrappers[i].Delegate = Delegate.Combine(this._delegateWrappers[i].Delegate, d);
					return;
				}
			}
			ComEventsMethod.DelegateWrapper[] array = new ComEventsMethod.DelegateWrapper[num + 1];
			if (num > 0)
			{
				this._delegateWrappers.CopyTo(array, 0);
			}
			ComEventsMethod.DelegateWrapper delegateWrapper = new ComEventsMethod.DelegateWrapper(d);
			array[num] = delegateWrapper;
			this._delegateWrappers = array;
		}

		// Token: 0x060061F8 RID: 25080 RVA: 0x0014D394 File Offset: 0x0014B594
		internal void RemoveDelegate(Delegate d)
		{
			int num = this._delegateWrappers.Length;
			int num2 = -1;
			for (int i = 0; i < num; i++)
			{
				if (this._delegateWrappers[i].Delegate.GetType() == d.GetType())
				{
					num2 = i;
					break;
				}
			}
			if (num2 < 0)
			{
				return;
			}
			Delegate @delegate = Delegate.Remove(this._delegateWrappers[num2].Delegate, d);
			if (@delegate != null)
			{
				this._delegateWrappers[num2].Delegate = @delegate;
				return;
			}
			if (num == 1)
			{
				this._delegateWrappers = null;
				return;
			}
			ComEventsMethod.DelegateWrapper[] array = new ComEventsMethod.DelegateWrapper[num - 1];
			int j;
			for (j = 0; j < num2; j++)
			{
				array[j] = this._delegateWrappers[j];
			}
			while (j < num - 1)
			{
				array[j] = this._delegateWrappers[j + 1];
				j++;
			}
			this._delegateWrappers = array;
		}

		// Token: 0x060061F9 RID: 25081 RVA: 0x0014D464 File Offset: 0x0014B664
		internal object Invoke(object[] args)
		{
			object result = null;
			ComEventsMethod.DelegateWrapper[] delegateWrappers = this._delegateWrappers;
			foreach (ComEventsMethod.DelegateWrapper delegateWrapper in delegateWrappers)
			{
				if (delegateWrapper != null && delegateWrapper.Delegate != null)
				{
					result = delegateWrapper.Invoke(args);
				}
			}
			return result;
		}

		// Token: 0x04002BFC RID: 11260
		private ComEventsMethod.DelegateWrapper[] _delegateWrappers;

		// Token: 0x04002BFD RID: 11261
		private int _dispid;

		// Token: 0x04002BFE RID: 11262
		private ComEventsMethod _next;

		// Token: 0x02000C64 RID: 3172
		internal class DelegateWrapper
		{
			// Token: 0x06006FE4 RID: 28644 RVA: 0x0018097C File Offset: 0x0017EB7C
			public DelegateWrapper(Delegate d)
			{
				this._d = d;
			}

			// Token: 0x1700134B RID: 4939
			// (get) Token: 0x06006FE5 RID: 28645 RVA: 0x0018098B File Offset: 0x0017EB8B
			// (set) Token: 0x06006FE6 RID: 28646 RVA: 0x00180993 File Offset: 0x0017EB93
			public Delegate Delegate
			{
				get
				{
					return this._d;
				}
				set
				{
					this._d = value;
				}
			}

			// Token: 0x06006FE7 RID: 28647 RVA: 0x0018099C File Offset: 0x0017EB9C
			public object Invoke(object[] args)
			{
				if (this._d == null)
				{
					return null;
				}
				if (!this._once)
				{
					this.PreProcessSignature();
					this._once = true;
				}
				if (this._cachedTargetTypes != null && this._expectedParamsCount == args.Length)
				{
					for (int i = 0; i < this._expectedParamsCount; i++)
					{
						if (this._cachedTargetTypes[i] != null)
						{
							args[i] = Enum.ToObject(this._cachedTargetTypes[i], args[i]);
						}
					}
				}
				return this._d.DynamicInvoke(args);
			}

			// Token: 0x06006FE8 RID: 28648 RVA: 0x00180A1C File Offset: 0x0017EC1C
			private void PreProcessSignature()
			{
				ParameterInfo[] parameters = this._d.Method.GetParameters();
				this._expectedParamsCount = parameters.Length;
				Type[] array = new Type[this._expectedParamsCount];
				bool flag = false;
				for (int i = 0; i < this._expectedParamsCount; i++)
				{
					ParameterInfo parameterInfo = parameters[i];
					if (parameterInfo.ParameterType.IsByRef && parameterInfo.ParameterType.HasElementType && parameterInfo.ParameterType.GetElementType().IsEnum)
					{
						flag = true;
						array[i] = parameterInfo.ParameterType.GetElementType();
					}
				}
				if (flag)
				{
					this._cachedTargetTypes = array;
				}
			}

			// Token: 0x04003767 RID: 14183
			private Delegate _d;

			// Token: 0x04003768 RID: 14184
			private bool _once;

			// Token: 0x04003769 RID: 14185
			private int _expectedParamsCount;

			// Token: 0x0400376A RID: 14186
			private Type[] _cachedTargetTypes;
		}
	}
}
