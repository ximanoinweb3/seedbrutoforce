using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020005A8 RID: 1448
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public struct CustomAttributeNamedArgument
	{
		// Token: 0x06004420 RID: 17440 RVA: 0x000FA1A7 File Offset: 0x000F83A7
		public static bool operator ==(CustomAttributeNamedArgument left, CustomAttributeNamedArgument right)
		{
			return left.Equals(right);
		}

		// Token: 0x06004421 RID: 17441 RVA: 0x000FA1BC File Offset: 0x000F83BC
		public static bool operator !=(CustomAttributeNamedArgument left, CustomAttributeNamedArgument right)
		{
			return !left.Equals(right);
		}

		// Token: 0x06004422 RID: 17442 RVA: 0x000FA1D4 File Offset: 0x000F83D4
		public CustomAttributeNamedArgument(MemberInfo memberInfo, object value)
		{
			if (memberInfo == null)
			{
				throw new ArgumentNullException("memberInfo");
			}
			FieldInfo fieldInfo = memberInfo as FieldInfo;
			PropertyInfo propertyInfo = memberInfo as PropertyInfo;
			Type argumentType;
			if (fieldInfo != null)
			{
				argumentType = fieldInfo.FieldType;
			}
			else
			{
				if (!(propertyInfo != null))
				{
					throw new ArgumentException(Environment.GetResourceString("Argument_InvalidMemberForNamedArgument"));
				}
				argumentType = propertyInfo.PropertyType;
			}
			this.m_memberInfo = memberInfo;
			this.m_value = new CustomAttributeTypedArgument(argumentType, value);
		}

		// Token: 0x06004423 RID: 17443 RVA: 0x000FA24D File Offset: 0x000F844D
		public CustomAttributeNamedArgument(MemberInfo memberInfo, CustomAttributeTypedArgument typedArgument)
		{
			if (memberInfo == null)
			{
				throw new ArgumentNullException("memberInfo");
			}
			this.m_memberInfo = memberInfo;
			this.m_value = typedArgument;
		}

		// Token: 0x06004424 RID: 17444 RVA: 0x000FA274 File Offset: 0x000F8474
		public override string ToString()
		{
			if (this.m_memberInfo == null)
			{
				return base.ToString();
			}
			return string.Format(CultureInfo.CurrentCulture, "{0} = {1}", this.MemberInfo.Name, this.TypedValue.ToString(this.ArgumentType != typeof(object)));
		}

		// Token: 0x06004425 RID: 17445 RVA: 0x000FA2DD File Offset: 0x000F84DD
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06004426 RID: 17446 RVA: 0x000FA2EF File Offset: 0x000F84EF
		public override bool Equals(object obj)
		{
			return obj == this;
		}

		// Token: 0x17000A35 RID: 2613
		// (get) Token: 0x06004427 RID: 17447 RVA: 0x000FA2FF File Offset: 0x000F84FF
		internal Type ArgumentType
		{
			get
			{
				if (!(this.m_memberInfo is FieldInfo))
				{
					return ((PropertyInfo)this.m_memberInfo).PropertyType;
				}
				return ((FieldInfo)this.m_memberInfo).FieldType;
			}
		}

		// Token: 0x17000A36 RID: 2614
		// (get) Token: 0x06004428 RID: 17448 RVA: 0x000FA32F File Offset: 0x000F852F
		public MemberInfo MemberInfo
		{
			get
			{
				return this.m_memberInfo;
			}
		}

		// Token: 0x17000A37 RID: 2615
		// (get) Token: 0x06004429 RID: 17449 RVA: 0x000FA337 File Offset: 0x000F8537
		[__DynamicallyInvokable]
		public CustomAttributeTypedArgument TypedValue
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_value;
			}
		}

		// Token: 0x17000A38 RID: 2616
		// (get) Token: 0x0600442A RID: 17450 RVA: 0x000FA33F File Offset: 0x000F853F
		[__DynamicallyInvokable]
		public string MemberName
		{
			[__DynamicallyInvokable]
			get
			{
				return this.MemberInfo.Name;
			}
		}

		// Token: 0x17000A39 RID: 2617
		// (get) Token: 0x0600442B RID: 17451 RVA: 0x000FA34C File Offset: 0x000F854C
		[__DynamicallyInvokable]
		public bool IsField
		{
			[__DynamicallyInvokable]
			get
			{
				return this.MemberInfo is FieldInfo;
			}
		}

		// Token: 0x04001BA5 RID: 7077
		private MemberInfo m_memberInfo;

		// Token: 0x04001BA6 RID: 7078
		private CustomAttributeTypedArgument m_value;
	}
}
