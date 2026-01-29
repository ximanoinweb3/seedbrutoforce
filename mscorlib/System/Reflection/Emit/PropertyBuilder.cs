using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;

namespace System.Reflection.Emit
{
	// Token: 0x02000630 RID: 1584
	[ClassInterface(ClassInterfaceType.None)]
	[ComDefaultInterface(typeof(_PropertyBuilder))]
	[ComVisible(true)]
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class PropertyBuilder : PropertyInfo, _PropertyBuilder
	{
		// Token: 0x06004BA8 RID: 19368 RVA: 0x00112521 File Offset: 0x00110721
		private PropertyBuilder()
		{
		}

		// Token: 0x06004BA9 RID: 19369 RVA: 0x0011252C File Offset: 0x0011072C
		internal PropertyBuilder(ModuleBuilder mod, string name, SignatureHelper sig, PropertyAttributes attr, Type returnType, PropertyToken prToken, TypeBuilder containingType)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name.Length == 0)
			{
				throw new ArgumentException(Environment.GetResourceString("Argument_EmptyName"), "name");
			}
			if (name[0] == '\0')
			{
				throw new ArgumentException(Environment.GetResourceString("Argument_IllegalName"), "name");
			}
			this.m_name = name;
			this.m_moduleBuilder = mod;
			this.m_signature = sig;
			this.m_attributes = attr;
			this.m_returnType = returnType;
			this.m_prToken = prToken;
			this.m_tkProperty = prToken.Token;
			this.m_containingType = containingType;
		}

		// Token: 0x06004BAA RID: 19370 RVA: 0x001125CA File Offset: 0x001107CA
		[SecuritySafeCritical]
		public void SetConstant(object defaultValue)
		{
			this.m_containingType.ThrowIfCreated();
			TypeBuilder.SetConstantValue(this.m_moduleBuilder, this.m_prToken.Token, this.m_returnType, defaultValue);
		}

		// Token: 0x17000BF3 RID: 3059
		// (get) Token: 0x06004BAB RID: 19371 RVA: 0x001125F4 File Offset: 0x001107F4
		public PropertyToken PropertyToken
		{
			get
			{
				return this.m_prToken;
			}
		}

		// Token: 0x17000BF4 RID: 3060
		// (get) Token: 0x06004BAC RID: 19372 RVA: 0x001125FC File Offset: 0x001107FC
		internal int MetadataTokenInternal
		{
			get
			{
				return this.m_tkProperty;
			}
		}

		// Token: 0x17000BF5 RID: 3061
		// (get) Token: 0x06004BAD RID: 19373 RVA: 0x00112604 File Offset: 0x00110804
		public override Module Module
		{
			get
			{
				return this.m_containingType.Module;
			}
		}

		// Token: 0x06004BAE RID: 19374 RVA: 0x00112614 File Offset: 0x00110814
		[SecurityCritical]
		private void SetMethodSemantics(MethodBuilder mdBuilder, MethodSemanticsAttributes semantics)
		{
			if (mdBuilder == null)
			{
				throw new ArgumentNullException("mdBuilder");
			}
			this.m_containingType.ThrowIfCreated();
			TypeBuilder.DefineMethodSemantics(this.m_moduleBuilder.GetNativeHandle(), this.m_prToken.Token, semantics, mdBuilder.GetToken().Token);
		}

		// Token: 0x06004BAF RID: 19375 RVA: 0x0011266A File Offset: 0x0011086A
		[SecuritySafeCritical]
		public void SetGetMethod(MethodBuilder mdBuilder)
		{
			this.SetMethodSemantics(mdBuilder, MethodSemanticsAttributes.Getter);
			this.m_getMethod = mdBuilder;
		}

		// Token: 0x06004BB0 RID: 19376 RVA: 0x0011267B File Offset: 0x0011087B
		[SecuritySafeCritical]
		public void SetSetMethod(MethodBuilder mdBuilder)
		{
			this.SetMethodSemantics(mdBuilder, MethodSemanticsAttributes.Setter);
			this.m_setMethod = mdBuilder;
		}

		// Token: 0x06004BB1 RID: 19377 RVA: 0x0011268C File Offset: 0x0011088C
		[SecuritySafeCritical]
		public void AddOtherMethod(MethodBuilder mdBuilder)
		{
			this.SetMethodSemantics(mdBuilder, MethodSemanticsAttributes.Other);
		}

		// Token: 0x06004BB2 RID: 19378 RVA: 0x00112698 File Offset: 0x00110898
		[SecuritySafeCritical]
		[ComVisible(true)]
		public void SetCustomAttribute(ConstructorInfo con, byte[] binaryAttribute)
		{
			if (con == null)
			{
				throw new ArgumentNullException("con");
			}
			if (binaryAttribute == null)
			{
				throw new ArgumentNullException("binaryAttribute");
			}
			this.m_containingType.ThrowIfCreated();
			TypeBuilder.DefineCustomAttribute(this.m_moduleBuilder, this.m_prToken.Token, this.m_moduleBuilder.GetConstructorToken(con).Token, binaryAttribute, false, false);
		}

		// Token: 0x06004BB3 RID: 19379 RVA: 0x001126FF File Offset: 0x001108FF
		[SecuritySafeCritical]
		public void SetCustomAttribute(CustomAttributeBuilder customBuilder)
		{
			if (customBuilder == null)
			{
				throw new ArgumentNullException("customBuilder");
			}
			this.m_containingType.ThrowIfCreated();
			customBuilder.CreateCustomAttribute(this.m_moduleBuilder, this.m_prToken.Token);
		}

		// Token: 0x06004BB4 RID: 19380 RVA: 0x00112731 File Offset: 0x00110931
		public override object GetValue(object obj, object[] index)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_DynamicModule"));
		}

		// Token: 0x06004BB5 RID: 19381 RVA: 0x00112742 File Offset: 0x00110942
		public override object GetValue(object obj, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_DynamicModule"));
		}

		// Token: 0x06004BB6 RID: 19382 RVA: 0x00112753 File Offset: 0x00110953
		public override void SetValue(object obj, object value, object[] index)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_DynamicModule"));
		}

		// Token: 0x06004BB7 RID: 19383 RVA: 0x00112764 File Offset: 0x00110964
		public override void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_DynamicModule"));
		}

		// Token: 0x06004BB8 RID: 19384 RVA: 0x00112775 File Offset: 0x00110975
		public override MethodInfo[] GetAccessors(bool nonPublic)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_DynamicModule"));
		}

		// Token: 0x06004BB9 RID: 19385 RVA: 0x00112786 File Offset: 0x00110986
		public override MethodInfo GetGetMethod(bool nonPublic)
		{
			if (nonPublic || this.m_getMethod == null)
			{
				return this.m_getMethod;
			}
			if ((this.m_getMethod.Attributes & MethodAttributes.Public) == MethodAttributes.Public)
			{
				return this.m_getMethod;
			}
			return null;
		}

		// Token: 0x06004BBA RID: 19386 RVA: 0x001127B8 File Offset: 0x001109B8
		public override MethodInfo GetSetMethod(bool nonPublic)
		{
			if (nonPublic || this.m_setMethod == null)
			{
				return this.m_setMethod;
			}
			if ((this.m_setMethod.Attributes & MethodAttributes.Public) == MethodAttributes.Public)
			{
				return this.m_setMethod;
			}
			return null;
		}

		// Token: 0x06004BBB RID: 19387 RVA: 0x001127EA File Offset: 0x001109EA
		public override ParameterInfo[] GetIndexParameters()
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_DynamicModule"));
		}

		// Token: 0x17000BF6 RID: 3062
		// (get) Token: 0x06004BBC RID: 19388 RVA: 0x001127FB File Offset: 0x001109FB
		public override Type PropertyType
		{
			get
			{
				return this.m_returnType;
			}
		}

		// Token: 0x17000BF7 RID: 3063
		// (get) Token: 0x06004BBD RID: 19389 RVA: 0x00112803 File Offset: 0x00110A03
		public override PropertyAttributes Attributes
		{
			get
			{
				return this.m_attributes;
			}
		}

		// Token: 0x17000BF8 RID: 3064
		// (get) Token: 0x06004BBE RID: 19390 RVA: 0x0011280B File Offset: 0x00110A0B
		public override bool CanRead
		{
			get
			{
				return this.m_getMethod != null;
			}
		}

		// Token: 0x17000BF9 RID: 3065
		// (get) Token: 0x06004BBF RID: 19391 RVA: 0x0011281E File Offset: 0x00110A1E
		public override bool CanWrite
		{
			get
			{
				return this.m_setMethod != null;
			}
		}

		// Token: 0x06004BC0 RID: 19392 RVA: 0x00112831 File Offset: 0x00110A31
		public override object[] GetCustomAttributes(bool inherit)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_DynamicModule"));
		}

		// Token: 0x06004BC1 RID: 19393 RVA: 0x00112842 File Offset: 0x00110A42
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_DynamicModule"));
		}

		// Token: 0x06004BC2 RID: 19394 RVA: 0x00112853 File Offset: 0x00110A53
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_DynamicModule"));
		}

		// Token: 0x06004BC3 RID: 19395 RVA: 0x00112864 File Offset: 0x00110A64
		void _PropertyBuilder.GetTypeInfoCount(out uint pcTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004BC4 RID: 19396 RVA: 0x0011286B File Offset: 0x00110A6B
		void _PropertyBuilder.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004BC5 RID: 19397 RVA: 0x00112872 File Offset: 0x00110A72
		void _PropertyBuilder.GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004BC6 RID: 19398 RVA: 0x00112879 File Offset: 0x00110A79
		void _PropertyBuilder.Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000BFA RID: 3066
		// (get) Token: 0x06004BC7 RID: 19399 RVA: 0x00112880 File Offset: 0x00110A80
		public override string Name
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x17000BFB RID: 3067
		// (get) Token: 0x06004BC8 RID: 19400 RVA: 0x00112888 File Offset: 0x00110A88
		public override Type DeclaringType
		{
			get
			{
				return this.m_containingType;
			}
		}

		// Token: 0x17000BFC RID: 3068
		// (get) Token: 0x06004BC9 RID: 19401 RVA: 0x00112890 File Offset: 0x00110A90
		public override Type ReflectedType
		{
			get
			{
				return this.m_containingType;
			}
		}

		// Token: 0x040020D6 RID: 8406
		private string m_name;

		// Token: 0x040020D7 RID: 8407
		private PropertyToken m_prToken;

		// Token: 0x040020D8 RID: 8408
		private int m_tkProperty;

		// Token: 0x040020D9 RID: 8409
		private ModuleBuilder m_moduleBuilder;

		// Token: 0x040020DA RID: 8410
		private SignatureHelper m_signature;

		// Token: 0x040020DB RID: 8411
		private PropertyAttributes m_attributes;

		// Token: 0x040020DC RID: 8412
		private Type m_returnType;

		// Token: 0x040020DD RID: 8413
		private MethodInfo m_getMethod;

		// Token: 0x040020DE RID: 8414
		private MethodInfo m_setMethod;

		// Token: 0x040020DF RID: 8415
		private TypeBuilder m_containingType;
	}
}
