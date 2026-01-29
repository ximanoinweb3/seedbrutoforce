using System;
using System.Globalization;
using System.Security;

namespace System.Reflection.Emit
{
	// Token: 0x0200061F RID: 1567
	internal sealed class SymbolMethod : MethodInfo
	{
		// Token: 0x06004AAC RID: 19116 RVA: 0x0010D820 File Offset: 0x0010BA20
		[SecurityCritical]
		internal SymbolMethod(ModuleBuilder mod, MethodToken token, Type arrayClass, string methodName, CallingConventions callingConvention, Type returnType, Type[] parameterTypes)
		{
			this.m_mdMethod = token;
			this.m_returnType = returnType;
			if (parameterTypes != null)
			{
				this.m_parameterTypes = new Type[parameterTypes.Length];
				Array.Copy(parameterTypes, this.m_parameterTypes, parameterTypes.Length);
			}
			else
			{
				this.m_parameterTypes = EmptyArray<Type>.Value;
			}
			this.m_module = mod;
			this.m_containingType = arrayClass;
			this.m_name = methodName;
			this.m_callingConvention = callingConvention;
			this.m_signature = SignatureHelper.GetMethodSigHelper(mod, callingConvention, returnType, null, null, parameterTypes, null, null);
		}

		// Token: 0x06004AAD RID: 19117 RVA: 0x0010D8A7 File Offset: 0x0010BAA7
		internal override Type[] GetParameterTypes()
		{
			return this.m_parameterTypes;
		}

		// Token: 0x06004AAE RID: 19118 RVA: 0x0010D8AF File Offset: 0x0010BAAF
		internal MethodToken GetToken(ModuleBuilder mod)
		{
			return mod.GetArrayMethodToken(this.m_containingType, this.m_name, this.m_callingConvention, this.m_returnType, this.m_parameterTypes);
		}

		// Token: 0x17000BCE RID: 3022
		// (get) Token: 0x06004AAF RID: 19119 RVA: 0x0010D8D5 File Offset: 0x0010BAD5
		public override Module Module
		{
			get
			{
				return this.m_module;
			}
		}

		// Token: 0x17000BCF RID: 3023
		// (get) Token: 0x06004AB0 RID: 19120 RVA: 0x0010D8DD File Offset: 0x0010BADD
		public override Type ReflectedType
		{
			get
			{
				return this.m_containingType;
			}
		}

		// Token: 0x17000BD0 RID: 3024
		// (get) Token: 0x06004AB1 RID: 19121 RVA: 0x0010D8E5 File Offset: 0x0010BAE5
		public override string Name
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x17000BD1 RID: 3025
		// (get) Token: 0x06004AB2 RID: 19122 RVA: 0x0010D8ED File Offset: 0x0010BAED
		public override Type DeclaringType
		{
			get
			{
				return this.m_containingType;
			}
		}

		// Token: 0x06004AB3 RID: 19123 RVA: 0x0010D8F5 File Offset: 0x0010BAF5
		public override ParameterInfo[] GetParameters()
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_SymbolMethod"));
		}

		// Token: 0x06004AB4 RID: 19124 RVA: 0x0010D906 File Offset: 0x0010BB06
		public override MethodImplAttributes GetMethodImplementationFlags()
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_SymbolMethod"));
		}

		// Token: 0x17000BD2 RID: 3026
		// (get) Token: 0x06004AB5 RID: 19125 RVA: 0x0010D917 File Offset: 0x0010BB17
		public override MethodAttributes Attributes
		{
			get
			{
				throw new NotSupportedException(Environment.GetResourceString("NotSupported_SymbolMethod"));
			}
		}

		// Token: 0x17000BD3 RID: 3027
		// (get) Token: 0x06004AB6 RID: 19126 RVA: 0x0010D928 File Offset: 0x0010BB28
		public override CallingConventions CallingConvention
		{
			get
			{
				return this.m_callingConvention;
			}
		}

		// Token: 0x17000BD4 RID: 3028
		// (get) Token: 0x06004AB7 RID: 19127 RVA: 0x0010D930 File Offset: 0x0010BB30
		public override RuntimeMethodHandle MethodHandle
		{
			get
			{
				throw new NotSupportedException(Environment.GetResourceString("NotSupported_SymbolMethod"));
			}
		}

		// Token: 0x17000BD5 RID: 3029
		// (get) Token: 0x06004AB8 RID: 19128 RVA: 0x0010D941 File Offset: 0x0010BB41
		public override Type ReturnType
		{
			get
			{
				return this.m_returnType;
			}
		}

		// Token: 0x17000BD6 RID: 3030
		// (get) Token: 0x06004AB9 RID: 19129 RVA: 0x0010D949 File Offset: 0x0010BB49
		public override ICustomAttributeProvider ReturnTypeCustomAttributes
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06004ABA RID: 19130 RVA: 0x0010D94C File Offset: 0x0010BB4C
		public override object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_SymbolMethod"));
		}

		// Token: 0x06004ABB RID: 19131 RVA: 0x0010D95D File Offset: 0x0010BB5D
		public override MethodInfo GetBaseDefinition()
		{
			return this;
		}

		// Token: 0x06004ABC RID: 19132 RVA: 0x0010D960 File Offset: 0x0010BB60
		public override object[] GetCustomAttributes(bool inherit)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_SymbolMethod"));
		}

		// Token: 0x06004ABD RID: 19133 RVA: 0x0010D971 File Offset: 0x0010BB71
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_SymbolMethod"));
		}

		// Token: 0x06004ABE RID: 19134 RVA: 0x0010D982 File Offset: 0x0010BB82
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_SymbolMethod"));
		}

		// Token: 0x06004ABF RID: 19135 RVA: 0x0010D993 File Offset: 0x0010BB93
		public Module GetModule()
		{
			return this.m_module;
		}

		// Token: 0x06004AC0 RID: 19136 RVA: 0x0010D99B File Offset: 0x0010BB9B
		public MethodToken GetToken()
		{
			return this.m_mdMethod;
		}

		// Token: 0x04001E8B RID: 7819
		private ModuleBuilder m_module;

		// Token: 0x04001E8C RID: 7820
		private Type m_containingType;

		// Token: 0x04001E8D RID: 7821
		private string m_name;

		// Token: 0x04001E8E RID: 7822
		private CallingConventions m_callingConvention;

		// Token: 0x04001E8F RID: 7823
		private Type m_returnType;

		// Token: 0x04001E90 RID: 7824
		private MethodToken m_mdMethod;

		// Token: 0x04001E91 RID: 7825
		private Type[] m_parameterTypes;

		// Token: 0x04001E92 RID: 7826
		private SignatureHelper m_signature;
	}
}
