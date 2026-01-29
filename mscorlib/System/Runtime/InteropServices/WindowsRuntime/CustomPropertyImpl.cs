using System;
using System.Globalization;
using System.Reflection;
using System.Security;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009E4 RID: 2532
	internal sealed class CustomPropertyImpl : ICustomProperty
	{
		// Token: 0x06006485 RID: 25733 RVA: 0x00154F24 File Offset: 0x00153124
		public CustomPropertyImpl(PropertyInfo propertyInfo)
		{
			if (propertyInfo == null)
			{
				throw new ArgumentNullException("propertyInfo");
			}
			this.m_property = propertyInfo;
		}

		// Token: 0x17001160 RID: 4448
		// (get) Token: 0x06006486 RID: 25734 RVA: 0x00154F47 File Offset: 0x00153147
		public string Name
		{
			get
			{
				return this.m_property.Name;
			}
		}

		// Token: 0x17001161 RID: 4449
		// (get) Token: 0x06006487 RID: 25735 RVA: 0x00154F54 File Offset: 0x00153154
		public bool CanRead
		{
			get
			{
				return this.m_property.GetGetMethod() != null;
			}
		}

		// Token: 0x17001162 RID: 4450
		// (get) Token: 0x06006488 RID: 25736 RVA: 0x00154F67 File Offset: 0x00153167
		public bool CanWrite
		{
			get
			{
				return this.m_property.GetSetMethod() != null;
			}
		}

		// Token: 0x06006489 RID: 25737 RVA: 0x00154F7A File Offset: 0x0015317A
		public object GetValue(object target)
		{
			return this.InvokeInternal(target, null, true);
		}

		// Token: 0x0600648A RID: 25738 RVA: 0x00154F85 File Offset: 0x00153185
		public object GetValue(object target, object indexValue)
		{
			return this.InvokeInternal(target, new object[]
			{
				indexValue
			}, true);
		}

		// Token: 0x0600648B RID: 25739 RVA: 0x00154F99 File Offset: 0x00153199
		public void SetValue(object target, object value)
		{
			this.InvokeInternal(target, new object[]
			{
				value
			}, false);
		}

		// Token: 0x0600648C RID: 25740 RVA: 0x00154FAE File Offset: 0x001531AE
		public void SetValue(object target, object value, object indexValue)
		{
			this.InvokeInternal(target, new object[]
			{
				indexValue,
				value
			}, false);
		}

		// Token: 0x0600648D RID: 25741 RVA: 0x00154FC8 File Offset: 0x001531C8
		[SecuritySafeCritical]
		private object InvokeInternal(object target, object[] args, bool getValue)
		{
			IGetProxyTarget getProxyTarget = target as IGetProxyTarget;
			if (getProxyTarget != null)
			{
				target = getProxyTarget.GetTarget();
			}
			MethodInfo methodInfo = getValue ? this.m_property.GetGetMethod(true) : this.m_property.GetSetMethod(true);
			if (methodInfo == null)
			{
				throw new ArgumentException(Environment.GetResourceString(getValue ? "Arg_GetMethNotFnd" : "Arg_SetMethNotFnd"));
			}
			if (!methodInfo.IsPublic)
			{
				throw new MethodAccessException(string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Arg_MethodAccessException_WithMethodName"), methodInfo.ToString(), methodInfo.DeclaringType.FullName));
			}
			RuntimeMethodInfo runtimeMethodInfo = methodInfo as RuntimeMethodInfo;
			if (runtimeMethodInfo == null)
			{
				throw new ArgumentException(Environment.GetResourceString("Argument_MustBeRuntimeMethodInfo"));
			}
			return runtimeMethodInfo.UnsafeInvoke(target, BindingFlags.Default, null, args, null);
		}

		// Token: 0x17001163 RID: 4451
		// (get) Token: 0x0600648E RID: 25742 RVA: 0x00155086 File Offset: 0x00153286
		public Type Type
		{
			get
			{
				return this.m_property.PropertyType;
			}
		}

		// Token: 0x04002C88 RID: 11400
		private PropertyInfo m_property;
	}
}
