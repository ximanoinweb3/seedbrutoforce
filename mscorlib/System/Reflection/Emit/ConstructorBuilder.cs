using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;

namespace System.Reflection.Emit
{
	// Token: 0x02000603 RID: 1539
	[ClassInterface(ClassInterfaceType.None)]
	[ComDefaultInterface(typeof(_ConstructorBuilder))]
	[ComVisible(true)]
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class ConstructorBuilder : ConstructorInfo, _ConstructorBuilder
	{
		// Token: 0x06004884 RID: 18564 RVA: 0x0010614B File Offset: 0x0010434B
		private ConstructorBuilder()
		{
		}

		// Token: 0x06004885 RID: 18565 RVA: 0x00106154 File Offset: 0x00104354
		[SecurityCritical]
		internal ConstructorBuilder(string name, MethodAttributes attributes, CallingConventions callingConvention, Type[] parameterTypes, Type[][] requiredCustomModifiers, Type[][] optionalCustomModifiers, ModuleBuilder mod, TypeBuilder type)
		{
			this.m_methodBuilder = new MethodBuilder(name, attributes, callingConvention, null, null, null, parameterTypes, requiredCustomModifiers, optionalCustomModifiers, mod, type, false);
			type.m_listMethods.Add(this.m_methodBuilder);
			int num;
			byte[] array = this.m_methodBuilder.GetMethodSignature().InternalGetSignature(out num);
			MethodToken token = this.m_methodBuilder.GetToken();
		}

		// Token: 0x06004886 RID: 18566 RVA: 0x001061B4 File Offset: 0x001043B4
		[SecurityCritical]
		internal ConstructorBuilder(string name, MethodAttributes attributes, CallingConventions callingConvention, Type[] parameterTypes, ModuleBuilder mod, TypeBuilder type) : this(name, attributes, callingConvention, parameterTypes, null, null, mod, type)
		{
		}

		// Token: 0x06004887 RID: 18567 RVA: 0x001061D2 File Offset: 0x001043D2
		internal override Type[] GetParameterTypes()
		{
			return this.m_methodBuilder.GetParameterTypes();
		}

		// Token: 0x06004888 RID: 18568 RVA: 0x001061DF File Offset: 0x001043DF
		private TypeBuilder GetTypeBuilder()
		{
			return this.m_methodBuilder.GetTypeBuilder();
		}

		// Token: 0x06004889 RID: 18569 RVA: 0x001061EC File Offset: 0x001043EC
		internal ModuleBuilder GetModuleBuilder()
		{
			return this.GetTypeBuilder().GetModuleBuilder();
		}

		// Token: 0x0600488A RID: 18570 RVA: 0x001061F9 File Offset: 0x001043F9
		public override string ToString()
		{
			return this.m_methodBuilder.ToString();
		}

		// Token: 0x17000B67 RID: 2919
		// (get) Token: 0x0600488B RID: 18571 RVA: 0x00106206 File Offset: 0x00104406
		internal int MetadataTokenInternal
		{
			get
			{
				return this.m_methodBuilder.MetadataTokenInternal;
			}
		}

		// Token: 0x17000B68 RID: 2920
		// (get) Token: 0x0600488C RID: 18572 RVA: 0x00106213 File Offset: 0x00104413
		public override Module Module
		{
			get
			{
				return this.m_methodBuilder.Module;
			}
		}

		// Token: 0x17000B69 RID: 2921
		// (get) Token: 0x0600488D RID: 18573 RVA: 0x00106220 File Offset: 0x00104420
		public override Type ReflectedType
		{
			get
			{
				return this.m_methodBuilder.ReflectedType;
			}
		}

		// Token: 0x17000B6A RID: 2922
		// (get) Token: 0x0600488E RID: 18574 RVA: 0x0010622D File Offset: 0x0010442D
		public override Type DeclaringType
		{
			get
			{
				return this.m_methodBuilder.DeclaringType;
			}
		}

		// Token: 0x17000B6B RID: 2923
		// (get) Token: 0x0600488F RID: 18575 RVA: 0x0010623A File Offset: 0x0010443A
		public override string Name
		{
			get
			{
				return this.m_methodBuilder.Name;
			}
		}

		// Token: 0x06004890 RID: 18576 RVA: 0x00106247 File Offset: 0x00104447
		public override object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_DynamicModule"));
		}

		// Token: 0x06004891 RID: 18577 RVA: 0x00106258 File Offset: 0x00104458
		public override ParameterInfo[] GetParameters()
		{
			ConstructorInfo constructor = this.GetTypeBuilder().GetConstructor(this.m_methodBuilder.m_parameterTypes);
			return constructor.GetParameters();
		}

		// Token: 0x17000B6C RID: 2924
		// (get) Token: 0x06004892 RID: 18578 RVA: 0x00106282 File Offset: 0x00104482
		public override MethodAttributes Attributes
		{
			get
			{
				return this.m_methodBuilder.Attributes;
			}
		}

		// Token: 0x06004893 RID: 18579 RVA: 0x0010628F File Offset: 0x0010448F
		public override MethodImplAttributes GetMethodImplementationFlags()
		{
			return this.m_methodBuilder.GetMethodImplementationFlags();
		}

		// Token: 0x17000B6D RID: 2925
		// (get) Token: 0x06004894 RID: 18580 RVA: 0x0010629C File Offset: 0x0010449C
		public override RuntimeMethodHandle MethodHandle
		{
			get
			{
				return this.m_methodBuilder.MethodHandle;
			}
		}

		// Token: 0x06004895 RID: 18581 RVA: 0x001062A9 File Offset: 0x001044A9
		public override object Invoke(BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
		{
			throw new NotSupportedException(Environment.GetResourceString("NotSupported_DynamicModule"));
		}

		// Token: 0x06004896 RID: 18582 RVA: 0x001062BA File Offset: 0x001044BA
		public override object[] GetCustomAttributes(bool inherit)
		{
			return this.m_methodBuilder.GetCustomAttributes(inherit);
		}

		// Token: 0x06004897 RID: 18583 RVA: 0x001062C8 File Offset: 0x001044C8
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return this.m_methodBuilder.GetCustomAttributes(attributeType, inherit);
		}

		// Token: 0x06004898 RID: 18584 RVA: 0x001062D7 File Offset: 0x001044D7
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return this.m_methodBuilder.IsDefined(attributeType, inherit);
		}

		// Token: 0x06004899 RID: 18585 RVA: 0x001062E6 File Offset: 0x001044E6
		public MethodToken GetToken()
		{
			return this.m_methodBuilder.GetToken();
		}

		// Token: 0x0600489A RID: 18586 RVA: 0x001062F3 File Offset: 0x001044F3
		public ParameterBuilder DefineParameter(int iSequence, ParameterAttributes attributes, string strParamName)
		{
			attributes &= ~ParameterAttributes.ReservedMask;
			return this.m_methodBuilder.DefineParameter(iSequence, attributes, strParamName);
		}

		// Token: 0x0600489B RID: 18587 RVA: 0x0010630C File Offset: 0x0010450C
		public void SetSymCustomAttribute(string name, byte[] data)
		{
			this.m_methodBuilder.SetSymCustomAttribute(name, data);
		}

		// Token: 0x0600489C RID: 18588 RVA: 0x0010631B File Offset: 0x0010451B
		public ILGenerator GetILGenerator()
		{
			if (this.m_isDefaultConstructor)
			{
				throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_DefaultConstructorILGen"));
			}
			return this.m_methodBuilder.GetILGenerator();
		}

		// Token: 0x0600489D RID: 18589 RVA: 0x00106340 File Offset: 0x00104540
		public ILGenerator GetILGenerator(int streamSize)
		{
			if (this.m_isDefaultConstructor)
			{
				throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_DefaultConstructorILGen"));
			}
			return this.m_methodBuilder.GetILGenerator(streamSize);
		}

		// Token: 0x0600489E RID: 18590 RVA: 0x00106366 File Offset: 0x00104566
		public void SetMethodBody(byte[] il, int maxStack, byte[] localSignature, IEnumerable<ExceptionHandler> exceptionHandlers, IEnumerable<int> tokenFixups)
		{
			if (this.m_isDefaultConstructor)
			{
				throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_DefaultConstructorDefineBody"));
			}
			this.m_methodBuilder.SetMethodBody(il, maxStack, localSignature, exceptionHandlers, tokenFixups);
		}

		// Token: 0x0600489F RID: 18591 RVA: 0x00106394 File Offset: 0x00104594
		[SecuritySafeCritical]
		public void AddDeclarativeSecurity(SecurityAction action, PermissionSet pset)
		{
			if (pset == null)
			{
				throw new ArgumentNullException("pset");
			}
			if (!Enum.IsDefined(typeof(SecurityAction), action) || action == SecurityAction.RequestMinimum || action == SecurityAction.RequestOptional || action == SecurityAction.RequestRefuse)
			{
				throw new ArgumentOutOfRangeException("action");
			}
			if (this.m_methodBuilder.IsTypeCreated())
			{
				throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_TypeHasBeenCreated"));
			}
			byte[] array = pset.EncodeXml();
			TypeBuilder.AddDeclarativeSecurity(this.GetModuleBuilder().GetNativeHandle(), this.GetToken().Token, action, array, array.Length);
		}

		// Token: 0x17000B6E RID: 2926
		// (get) Token: 0x060048A0 RID: 18592 RVA: 0x00106426 File Offset: 0x00104626
		public override CallingConventions CallingConvention
		{
			get
			{
				if (this.DeclaringType.IsGenericType)
				{
					return CallingConventions.HasThis;
				}
				return CallingConventions.Standard;
			}
		}

		// Token: 0x060048A1 RID: 18593 RVA: 0x00106439 File Offset: 0x00104639
		public Module GetModule()
		{
			return this.m_methodBuilder.GetModule();
		}

		// Token: 0x17000B6F RID: 2927
		// (get) Token: 0x060048A2 RID: 18594 RVA: 0x00106446 File Offset: 0x00104646
		[Obsolete("This property has been deprecated. http://go.microsoft.com/fwlink/?linkid=14202")]
		public Type ReturnType
		{
			get
			{
				return this.GetReturnType();
			}
		}

		// Token: 0x060048A3 RID: 18595 RVA: 0x0010644E File Offset: 0x0010464E
		internal override Type GetReturnType()
		{
			return this.m_methodBuilder.ReturnType;
		}

		// Token: 0x17000B70 RID: 2928
		// (get) Token: 0x060048A4 RID: 18596 RVA: 0x0010645B File Offset: 0x0010465B
		public string Signature
		{
			get
			{
				return this.m_methodBuilder.Signature;
			}
		}

		// Token: 0x060048A5 RID: 18597 RVA: 0x00106468 File Offset: 0x00104668
		[ComVisible(true)]
		public void SetCustomAttribute(ConstructorInfo con, byte[] binaryAttribute)
		{
			this.m_methodBuilder.SetCustomAttribute(con, binaryAttribute);
		}

		// Token: 0x060048A6 RID: 18598 RVA: 0x00106477 File Offset: 0x00104677
		public void SetCustomAttribute(CustomAttributeBuilder customBuilder)
		{
			this.m_methodBuilder.SetCustomAttribute(customBuilder);
		}

		// Token: 0x060048A7 RID: 18599 RVA: 0x00106485 File Offset: 0x00104685
		public void SetImplementationFlags(MethodImplAttributes attributes)
		{
			this.m_methodBuilder.SetImplementationFlags(attributes);
		}

		// Token: 0x17000B71 RID: 2929
		// (get) Token: 0x060048A8 RID: 18600 RVA: 0x00106493 File Offset: 0x00104693
		// (set) Token: 0x060048A9 RID: 18601 RVA: 0x001064A0 File Offset: 0x001046A0
		public bool InitLocals
		{
			get
			{
				return this.m_methodBuilder.InitLocals;
			}
			set
			{
				this.m_methodBuilder.InitLocals = value;
			}
		}

		// Token: 0x060048AA RID: 18602 RVA: 0x001064AE File Offset: 0x001046AE
		void _ConstructorBuilder.GetTypeInfoCount(out uint pcTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060048AB RID: 18603 RVA: 0x001064B5 File Offset: 0x001046B5
		void _ConstructorBuilder.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060048AC RID: 18604 RVA: 0x001064BC File Offset: 0x001046BC
		void _ConstructorBuilder.GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060048AD RID: 18605 RVA: 0x001064C3 File Offset: 0x001046C3
		void _ConstructorBuilder.Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr)
		{
			throw new NotImplementedException();
		}

		// Token: 0x04001DC8 RID: 7624
		private readonly MethodBuilder m_methodBuilder;

		// Token: 0x04001DC9 RID: 7625
		internal bool m_isDefaultConstructor;
	}
}
