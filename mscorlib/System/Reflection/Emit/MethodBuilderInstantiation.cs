using System;
using System.Globalization;

namespace System.Reflection.Emit
{
	// Token: 0x0200061C RID: 1564
	internal sealed class MethodBuilderInstantiation : MethodInfo
	{
		// Token: 0x06004A59 RID: 19033 RVA: 0x0010CF44 File Offset: 0x0010B144
		internal static MethodInfo MakeGenericMethod(MethodInfo method, Type[] inst)
		{
			if (!method.IsGenericMethodDefinition)
			{
				throw new InvalidOperationException();
			}
			return new MethodBuilderInstantiation(method, inst);
		}

		// Token: 0x06004A5A RID: 19034 RVA: 0x0010CF5B File Offset: 0x0010B15B
		internal MethodBuilderInstantiation(MethodInfo method, Type[] inst)
		{
			this.m_method = method;
			this.m_inst = inst;
		}

		// Token: 0x06004A5B RID: 19035 RVA: 0x0010CF71 File Offset: 0x0010B171
		internal override Type[] GetParameterTypes()
		{
			return this.m_method.GetParameterTypes();
		}

		// Token: 0x17000BB4 RID: 2996
		// (get) Token: 0x06004A5C RID: 19036 RVA: 0x0010CF7E File Offset: 0x0010B17E
		public override MemberTypes MemberType
		{
			get
			{
				return this.m_method.MemberType;
			}
		}

		// Token: 0x17000BB5 RID: 2997
		// (get) Token: 0x06004A5D RID: 19037 RVA: 0x0010CF8B File Offset: 0x0010B18B
		public override string Name
		{
			get
			{
				return this.m_method.Name;
			}
		}

		// Token: 0x17000BB6 RID: 2998
		// (get) Token: 0x06004A5E RID: 19038 RVA: 0x0010CF98 File Offset: 0x0010B198
		public override Type DeclaringType
		{
			get
			{
				return this.m_method.DeclaringType;
			}
		}

		// Token: 0x17000BB7 RID: 2999
		// (get) Token: 0x06004A5F RID: 19039 RVA: 0x0010CFA5 File Offset: 0x0010B1A5
		public override Type ReflectedType
		{
			get
			{
				return this.m_method.ReflectedType;
			}
		}

		// Token: 0x06004A60 RID: 19040 RVA: 0x0010CFB2 File Offset: 0x0010B1B2
		public override object[] GetCustomAttributes(bool inherit)
		{
			return this.m_method.GetCustomAttributes(inherit);
		}

		// Token: 0x06004A61 RID: 19041 RVA: 0x0010CFC0 File Offset: 0x0010B1C0
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return this.m_method.GetCustomAttributes(attributeType, inherit);
		}

		// Token: 0x06004A62 RID: 19042 RVA: 0x0010CFCF File Offset: 0x0010B1CF
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return this.m_method.IsDefined(attributeType, inherit);
		}

		// Token: 0x17000BB8 RID: 3000
		// (get) Token: 0x06004A63 RID: 19043 RVA: 0x0010CFDE File Offset: 0x0010B1DE
		public override Module Module
		{
			get
			{
				return this.m_method.Module;
			}
		}

		// Token: 0x06004A64 RID: 19044 RVA: 0x0010CFEB File Offset: 0x0010B1EB
		public new Type GetType()
		{
			return base.GetType();
		}

		// Token: 0x06004A65 RID: 19045 RVA: 0x0010CFF3 File Offset: 0x0010B1F3
		public override ParameterInfo[] GetParameters()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004A66 RID: 19046 RVA: 0x0010CFFA File Offset: 0x0010B1FA
		public override MethodImplAttributes GetMethodImplementationFlags()
		{
			return this.m_method.GetMethodImplementationFlags();
		}

		// Token: 0x17000BB9 RID: 3001
		// (get) Token: 0x06004A67 RID: 19047 RVA: 0x0010D007 File Offset: 0x0010B207
		public override RuntimeMethodHandle MethodHandle
		{
			get
			{
				throw new NotSupportedException(Environment.GetResourceString("NotSupported_DynamicModule"));
			}
		}

		// Token: 0x17000BBA RID: 3002
		// (get) Token: 0x06004A68 RID: 19048 RVA: 0x0010D018 File Offset: 0x0010B218
		public override MethodAttributes Attributes
		{
			get
			{
				return this.m_method.Attributes;
			}
		}

		// Token: 0x06004A69 RID: 19049 RVA: 0x0010D025 File Offset: 0x0010B225
		public override object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
		{
			throw new NotSupportedException();
		}

		// Token: 0x17000BBB RID: 3003
		// (get) Token: 0x06004A6A RID: 19050 RVA: 0x0010D02C File Offset: 0x0010B22C
		public override CallingConventions CallingConvention
		{
			get
			{
				return this.m_method.CallingConvention;
			}
		}

		// Token: 0x06004A6B RID: 19051 RVA: 0x0010D039 File Offset: 0x0010B239
		public override Type[] GetGenericArguments()
		{
			return this.m_inst;
		}

		// Token: 0x06004A6C RID: 19052 RVA: 0x0010D041 File Offset: 0x0010B241
		public override MethodInfo GetGenericMethodDefinition()
		{
			return this.m_method;
		}

		// Token: 0x17000BBC RID: 3004
		// (get) Token: 0x06004A6D RID: 19053 RVA: 0x0010D049 File Offset: 0x0010B249
		public override bool IsGenericMethodDefinition
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000BBD RID: 3005
		// (get) Token: 0x06004A6E RID: 19054 RVA: 0x0010D04C File Offset: 0x0010B24C
		public override bool ContainsGenericParameters
		{
			get
			{
				for (int i = 0; i < this.m_inst.Length; i++)
				{
					if (this.m_inst[i].ContainsGenericParameters)
					{
						return true;
					}
				}
				return this.DeclaringType != null && this.DeclaringType.ContainsGenericParameters;
			}
		}

		// Token: 0x06004A6F RID: 19055 RVA: 0x0010D09B File Offset: 0x0010B29B
		public override MethodInfo MakeGenericMethod(params Type[] arguments)
		{
			throw new InvalidOperationException(Environment.GetResourceString("Arg_NotGenericMethodDefinition"));
		}

		// Token: 0x17000BBE RID: 3006
		// (get) Token: 0x06004A70 RID: 19056 RVA: 0x0010D0AC File Offset: 0x0010B2AC
		public override bool IsGenericMethod
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000BBF RID: 3007
		// (get) Token: 0x06004A71 RID: 19057 RVA: 0x0010D0AF File Offset: 0x0010B2AF
		public override Type ReturnType
		{
			get
			{
				return this.m_method.ReturnType;
			}
		}

		// Token: 0x17000BC0 RID: 3008
		// (get) Token: 0x06004A72 RID: 19058 RVA: 0x0010D0BC File Offset: 0x0010B2BC
		public override ParameterInfo ReturnParameter
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000BC1 RID: 3009
		// (get) Token: 0x06004A73 RID: 19059 RVA: 0x0010D0C3 File Offset: 0x0010B2C3
		public override ICustomAttributeProvider ReturnTypeCustomAttributes
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x06004A74 RID: 19060 RVA: 0x0010D0CA File Offset: 0x0010B2CA
		public override MethodInfo GetBaseDefinition()
		{
			throw new NotSupportedException();
		}

		// Token: 0x04001E7E RID: 7806
		internal MethodInfo m_method;

		// Token: 0x04001E7F RID: 7807
		private Type[] m_inst;
	}
}
