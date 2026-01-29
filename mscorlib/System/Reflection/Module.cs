using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;

namespace System.Reflection
{
	// Token: 0x020005E0 RID: 1504
	[ClassInterface(ClassInterfaceType.None)]
	[ComDefaultInterface(typeof(_Module))]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[PermissionSet(SecurityAction.InheritanceDemand, Unrestricted = true)]
	[Serializable]
	public abstract class Module : _Module, ISerializable, ICustomAttributeProvider
	{
		// Token: 0x06004662 RID: 18018 RVA: 0x00100004 File Offset: 0x000FE204
		static Module()
		{
			__Filters @object = new __Filters();
			Module.FilterTypeName = new TypeFilter(@object.FilterTypeName);
			Module.FilterTypeNameIgnoreCase = new TypeFilter(@object.FilterTypeNameIgnoreCase);
		}

		// Token: 0x06004664 RID: 18020 RVA: 0x00100043 File Offset: 0x000FE243
		[__DynamicallyInvokable]
		public static bool operator ==(Module left, Module right)
		{
			return left == right || (left != null && right != null && !(left is RuntimeModule) && !(right is RuntimeModule) && left.Equals(right));
		}

		// Token: 0x06004665 RID: 18021 RVA: 0x0010006A File Offset: 0x000FE26A
		[__DynamicallyInvokable]
		public static bool operator !=(Module left, Module right)
		{
			return !(left == right);
		}

		// Token: 0x06004666 RID: 18022 RVA: 0x00100076 File Offset: 0x000FE276
		[__DynamicallyInvokable]
		public override bool Equals(object o)
		{
			return base.Equals(o);
		}

		// Token: 0x06004667 RID: 18023 RVA: 0x0010007F File Offset: 0x000FE27F
		[__DynamicallyInvokable]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06004668 RID: 18024 RVA: 0x00100087 File Offset: 0x000FE287
		[__DynamicallyInvokable]
		public override string ToString()
		{
			return this.ScopeName;
		}

		// Token: 0x17000AE7 RID: 2791
		// (get) Token: 0x06004669 RID: 18025 RVA: 0x0010008F File Offset: 0x000FE28F
		[__DynamicallyInvokable]
		public virtual IEnumerable<CustomAttributeData> CustomAttributes
		{
			[__DynamicallyInvokable]
			get
			{
				return this.GetCustomAttributesData();
			}
		}

		// Token: 0x0600466A RID: 18026 RVA: 0x00100097 File Offset: 0x000FE297
		public virtual object[] GetCustomAttributes(bool inherit)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600466B RID: 18027 RVA: 0x0010009E File Offset: 0x000FE29E
		public virtual object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600466C RID: 18028 RVA: 0x001000A5 File Offset: 0x000FE2A5
		public virtual bool IsDefined(Type attributeType, bool inherit)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600466D RID: 18029 RVA: 0x001000AC File Offset: 0x000FE2AC
		public virtual IList<CustomAttributeData> GetCustomAttributesData()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600466E RID: 18030 RVA: 0x001000B3 File Offset: 0x000FE2B3
		public MethodBase ResolveMethod(int metadataToken)
		{
			return this.ResolveMethod(metadataToken, null, null);
		}

		// Token: 0x0600466F RID: 18031 RVA: 0x001000C0 File Offset: 0x000FE2C0
		public virtual MethodBase ResolveMethod(int metadataToken, Type[] genericTypeArguments, Type[] genericMethodArguments)
		{
			RuntimeModule runtimeModule = this as RuntimeModule;
			if (runtimeModule != null)
			{
				return runtimeModule.ResolveMethod(metadataToken, genericTypeArguments, genericMethodArguments);
			}
			throw new NotImplementedException();
		}

		// Token: 0x06004670 RID: 18032 RVA: 0x001000EC File Offset: 0x000FE2EC
		public FieldInfo ResolveField(int metadataToken)
		{
			return this.ResolveField(metadataToken, null, null);
		}

		// Token: 0x06004671 RID: 18033 RVA: 0x001000F8 File Offset: 0x000FE2F8
		public virtual FieldInfo ResolveField(int metadataToken, Type[] genericTypeArguments, Type[] genericMethodArguments)
		{
			RuntimeModule runtimeModule = this as RuntimeModule;
			if (runtimeModule != null)
			{
				return runtimeModule.ResolveField(metadataToken, genericTypeArguments, genericMethodArguments);
			}
			throw new NotImplementedException();
		}

		// Token: 0x06004672 RID: 18034 RVA: 0x00100124 File Offset: 0x000FE324
		public Type ResolveType(int metadataToken)
		{
			return this.ResolveType(metadataToken, null, null);
		}

		// Token: 0x06004673 RID: 18035 RVA: 0x00100130 File Offset: 0x000FE330
		public virtual Type ResolveType(int metadataToken, Type[] genericTypeArguments, Type[] genericMethodArguments)
		{
			RuntimeModule runtimeModule = this as RuntimeModule;
			if (runtimeModule != null)
			{
				return runtimeModule.ResolveType(metadataToken, genericTypeArguments, genericMethodArguments);
			}
			throw new NotImplementedException();
		}

		// Token: 0x06004674 RID: 18036 RVA: 0x0010015C File Offset: 0x000FE35C
		public MemberInfo ResolveMember(int metadataToken)
		{
			return this.ResolveMember(metadataToken, null, null);
		}

		// Token: 0x06004675 RID: 18037 RVA: 0x00100168 File Offset: 0x000FE368
		public virtual MemberInfo ResolveMember(int metadataToken, Type[] genericTypeArguments, Type[] genericMethodArguments)
		{
			RuntimeModule runtimeModule = this as RuntimeModule;
			if (runtimeModule != null)
			{
				return runtimeModule.ResolveMember(metadataToken, genericTypeArguments, genericMethodArguments);
			}
			throw new NotImplementedException();
		}

		// Token: 0x06004676 RID: 18038 RVA: 0x00100194 File Offset: 0x000FE394
		public virtual byte[] ResolveSignature(int metadataToken)
		{
			RuntimeModule runtimeModule = this as RuntimeModule;
			if (runtimeModule != null)
			{
				return runtimeModule.ResolveSignature(metadataToken);
			}
			throw new NotImplementedException();
		}

		// Token: 0x06004677 RID: 18039 RVA: 0x001001C0 File Offset: 0x000FE3C0
		public virtual string ResolveString(int metadataToken)
		{
			RuntimeModule runtimeModule = this as RuntimeModule;
			if (runtimeModule != null)
			{
				return runtimeModule.ResolveString(metadataToken);
			}
			throw new NotImplementedException();
		}

		// Token: 0x06004678 RID: 18040 RVA: 0x001001EC File Offset: 0x000FE3EC
		public virtual void GetPEKind(out PortableExecutableKinds peKind, out ImageFileMachine machine)
		{
			RuntimeModule runtimeModule = this as RuntimeModule;
			if (runtimeModule != null)
			{
				runtimeModule.GetPEKind(out peKind, out machine);
			}
			throw new NotImplementedException();
		}

		// Token: 0x17000AE8 RID: 2792
		// (get) Token: 0x06004679 RID: 18041 RVA: 0x00100218 File Offset: 0x000FE418
		public virtual int MDStreamVersion
		{
			get
			{
				RuntimeModule runtimeModule = this as RuntimeModule;
				if (runtimeModule != null)
				{
					return runtimeModule.MDStreamVersion;
				}
				throw new NotImplementedException();
			}
		}

		// Token: 0x0600467A RID: 18042 RVA: 0x00100241 File Offset: 0x000FE441
		[SecurityCritical]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600467B RID: 18043 RVA: 0x00100248 File Offset: 0x000FE448
		[ComVisible(true)]
		public virtual Type GetType(string className, bool ignoreCase)
		{
			return this.GetType(className, false, ignoreCase);
		}

		// Token: 0x0600467C RID: 18044 RVA: 0x00100253 File Offset: 0x000FE453
		[ComVisible(true)]
		public virtual Type GetType(string className)
		{
			return this.GetType(className, false, false);
		}

		// Token: 0x0600467D RID: 18045 RVA: 0x0010025E File Offset: 0x000FE45E
		[ComVisible(true)]
		[__DynamicallyInvokable]
		public virtual Type GetType(string className, bool throwOnError, bool ignoreCase)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000AE9 RID: 2793
		// (get) Token: 0x0600467E RID: 18046 RVA: 0x00100265 File Offset: 0x000FE465
		[__DynamicallyInvokable]
		public virtual string FullyQualifiedName
		{
			[__DynamicallyInvokable]
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x0600467F RID: 18047 RVA: 0x0010026C File Offset: 0x000FE46C
		public virtual Type[] FindTypes(TypeFilter filter, object filterCriteria)
		{
			Type[] types = this.GetTypes();
			int num = 0;
			for (int i = 0; i < types.Length; i++)
			{
				if (filter != null && !filter(types[i], filterCriteria))
				{
					types[i] = null;
				}
				else
				{
					num++;
				}
			}
			if (num == types.Length)
			{
				return types;
			}
			Type[] array = new Type[num];
			num = 0;
			for (int j = 0; j < types.Length; j++)
			{
				if (types[j] != null)
				{
					array[num++] = types[j];
				}
			}
			return array;
		}

		// Token: 0x06004680 RID: 18048 RVA: 0x001002E4 File Offset: 0x000FE4E4
		public virtual Type[] GetTypes()
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000AEA RID: 2794
		// (get) Token: 0x06004681 RID: 18049 RVA: 0x001002EC File Offset: 0x000FE4EC
		public virtual Guid ModuleVersionId
		{
			get
			{
				RuntimeModule runtimeModule = this as RuntimeModule;
				if (runtimeModule != null)
				{
					return runtimeModule.ModuleVersionId;
				}
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000AEB RID: 2795
		// (get) Token: 0x06004682 RID: 18050 RVA: 0x00100318 File Offset: 0x000FE518
		public virtual int MetadataToken
		{
			get
			{
				RuntimeModule runtimeModule = this as RuntimeModule;
				if (runtimeModule != null)
				{
					return runtimeModule.MetadataToken;
				}
				throw new NotImplementedException();
			}
		}

		// Token: 0x06004683 RID: 18051 RVA: 0x00100344 File Offset: 0x000FE544
		public virtual bool IsResource()
		{
			RuntimeModule runtimeModule = this as RuntimeModule;
			if (runtimeModule != null)
			{
				return runtimeModule.IsResource();
			}
			throw new NotImplementedException();
		}

		// Token: 0x06004684 RID: 18052 RVA: 0x0010036D File Offset: 0x000FE56D
		public FieldInfo[] GetFields()
		{
			return this.GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
		}

		// Token: 0x06004685 RID: 18053 RVA: 0x00100378 File Offset: 0x000FE578
		public virtual FieldInfo[] GetFields(BindingFlags bindingFlags)
		{
			RuntimeModule runtimeModule = this as RuntimeModule;
			if (runtimeModule != null)
			{
				return runtimeModule.GetFields(bindingFlags);
			}
			throw new NotImplementedException();
		}

		// Token: 0x06004686 RID: 18054 RVA: 0x001003A2 File Offset: 0x000FE5A2
		public FieldInfo GetField(string name)
		{
			return this.GetField(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
		}

		// Token: 0x06004687 RID: 18055 RVA: 0x001003B0 File Offset: 0x000FE5B0
		public virtual FieldInfo GetField(string name, BindingFlags bindingAttr)
		{
			RuntimeModule runtimeModule = this as RuntimeModule;
			if (runtimeModule != null)
			{
				return runtimeModule.GetField(name, bindingAttr);
			}
			throw new NotImplementedException();
		}

		// Token: 0x06004688 RID: 18056 RVA: 0x001003DB File Offset: 0x000FE5DB
		public MethodInfo[] GetMethods()
		{
			return this.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
		}

		// Token: 0x06004689 RID: 18057 RVA: 0x001003E8 File Offset: 0x000FE5E8
		public virtual MethodInfo[] GetMethods(BindingFlags bindingFlags)
		{
			RuntimeModule runtimeModule = this as RuntimeModule;
			if (runtimeModule != null)
			{
				return runtimeModule.GetMethods(bindingFlags);
			}
			throw new NotImplementedException();
		}

		// Token: 0x0600468A RID: 18058 RVA: 0x00100414 File Offset: 0x000FE614
		public MethodInfo GetMethod(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (types == null)
			{
				throw new ArgumentNullException("types");
			}
			for (int i = 0; i < types.Length; i++)
			{
				if (types[i] == null)
				{
					throw new ArgumentNullException("types");
				}
			}
			return this.GetMethodImpl(name, bindingAttr, binder, callConvention, types, modifiers);
		}

		// Token: 0x0600468B RID: 18059 RVA: 0x00100474 File Offset: 0x000FE674
		public MethodInfo GetMethod(string name, Type[] types)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (types == null)
			{
				throw new ArgumentNullException("types");
			}
			for (int i = 0; i < types.Length; i++)
			{
				if (types[i] == null)
				{
					throw new ArgumentNullException("types");
				}
			}
			return this.GetMethodImpl(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public, null, CallingConventions.Any, types, null);
		}

		// Token: 0x0600468C RID: 18060 RVA: 0x001004CE File Offset: 0x000FE6CE
		public MethodInfo GetMethod(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			return this.GetMethodImpl(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public, null, CallingConventions.Any, null, null);
		}

		// Token: 0x0600468D RID: 18061 RVA: 0x001004EB File Offset: 0x000FE6EB
		protected virtual MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000AEC RID: 2796
		// (get) Token: 0x0600468E RID: 18062 RVA: 0x001004F4 File Offset: 0x000FE6F4
		public virtual string ScopeName
		{
			get
			{
				RuntimeModule runtimeModule = this as RuntimeModule;
				if (runtimeModule != null)
				{
					return runtimeModule.ScopeName;
				}
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000AED RID: 2797
		// (get) Token: 0x0600468F RID: 18063 RVA: 0x00100520 File Offset: 0x000FE720
		[__DynamicallyInvokable]
		public virtual string Name
		{
			[__DynamicallyInvokable]
			get
			{
				RuntimeModule runtimeModule = this as RuntimeModule;
				if (runtimeModule != null)
				{
					return runtimeModule.Name;
				}
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000AEE RID: 2798
		// (get) Token: 0x06004690 RID: 18064 RVA: 0x0010054C File Offset: 0x000FE74C
		[__DynamicallyInvokable]
		public virtual Assembly Assembly
		{
			[__DynamicallyInvokable]
			get
			{
				RuntimeModule runtimeModule = this as RuntimeModule;
				if (runtimeModule != null)
				{
					return runtimeModule.Assembly;
				}
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000AEF RID: 2799
		// (get) Token: 0x06004691 RID: 18065 RVA: 0x00100575 File Offset: 0x000FE775
		public ModuleHandle ModuleHandle
		{
			get
			{
				return this.GetModuleHandle();
			}
		}

		// Token: 0x06004692 RID: 18066 RVA: 0x0010057D File Offset: 0x000FE77D
		internal virtual ModuleHandle GetModuleHandle()
		{
			return ModuleHandle.EmptyHandle;
		}

		// Token: 0x06004693 RID: 18067 RVA: 0x00100584 File Offset: 0x000FE784
		public virtual X509Certificate GetSignerCertificate()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004694 RID: 18068 RVA: 0x0010058B File Offset: 0x000FE78B
		void _Module.GetTypeInfoCount(out uint pcTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004695 RID: 18069 RVA: 0x00100592 File Offset: 0x000FE792
		void _Module.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004696 RID: 18070 RVA: 0x00100599 File Offset: 0x000FE799
		void _Module.GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004697 RID: 18071 RVA: 0x001005A0 File Offset: 0x000FE7A0
		void _Module.Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr)
		{
			throw new NotImplementedException();
		}

		// Token: 0x04001CFF RID: 7423
		public static readonly TypeFilter FilterTypeName;

		// Token: 0x04001D00 RID: 7424
		public static readonly TypeFilter FilterTypeNameIgnoreCase;

		// Token: 0x04001D01 RID: 7425
		private const BindingFlags DefaultLookup = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public;
	}
}
