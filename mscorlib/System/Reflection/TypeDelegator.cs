using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020005F8 RID: 1528
	[ComVisible(true)]
	[Serializable]
	public class TypeDelegator : TypeInfo
	{
		// Token: 0x06004797 RID: 18327 RVA: 0x00102F5F File Offset: 0x0010115F
		public override bool IsAssignableFrom(TypeInfo typeInfo)
		{
			return !(typeInfo == null) && this.IsAssignableFrom(typeInfo.AsType());
		}

		// Token: 0x06004798 RID: 18328 RVA: 0x00102F78 File Offset: 0x00101178
		protected TypeDelegator()
		{
		}

		// Token: 0x06004799 RID: 18329 RVA: 0x00102F80 File Offset: 0x00101180
		public TypeDelegator(Type delegatingType)
		{
			if (delegatingType == null)
			{
				throw new ArgumentNullException("delegatingType");
			}
			this.typeImpl = delegatingType;
		}

		// Token: 0x17000B3F RID: 2879
		// (get) Token: 0x0600479A RID: 18330 RVA: 0x00102FA3 File Offset: 0x001011A3
		public override Guid GUID
		{
			get
			{
				return this.typeImpl.GUID;
			}
		}

		// Token: 0x17000B40 RID: 2880
		// (get) Token: 0x0600479B RID: 18331 RVA: 0x00102FB0 File Offset: 0x001011B0
		public override int MetadataToken
		{
			get
			{
				return this.typeImpl.MetadataToken;
			}
		}

		// Token: 0x0600479C RID: 18332 RVA: 0x00102FC0 File Offset: 0x001011C0
		public override object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters)
		{
			return this.typeImpl.InvokeMember(name, invokeAttr, binder, target, args, modifiers, culture, namedParameters);
		}

		// Token: 0x17000B41 RID: 2881
		// (get) Token: 0x0600479D RID: 18333 RVA: 0x00102FE5 File Offset: 0x001011E5
		public override Module Module
		{
			get
			{
				return this.typeImpl.Module;
			}
		}

		// Token: 0x17000B42 RID: 2882
		// (get) Token: 0x0600479E RID: 18334 RVA: 0x00102FF2 File Offset: 0x001011F2
		public override Assembly Assembly
		{
			get
			{
				return this.typeImpl.Assembly;
			}
		}

		// Token: 0x17000B43 RID: 2883
		// (get) Token: 0x0600479F RID: 18335 RVA: 0x00102FFF File Offset: 0x001011FF
		public override RuntimeTypeHandle TypeHandle
		{
			get
			{
				return this.typeImpl.TypeHandle;
			}
		}

		// Token: 0x17000B44 RID: 2884
		// (get) Token: 0x060047A0 RID: 18336 RVA: 0x0010300C File Offset: 0x0010120C
		public override string Name
		{
			get
			{
				return this.typeImpl.Name;
			}
		}

		// Token: 0x17000B45 RID: 2885
		// (get) Token: 0x060047A1 RID: 18337 RVA: 0x00103019 File Offset: 0x00101219
		public override string FullName
		{
			get
			{
				return this.typeImpl.FullName;
			}
		}

		// Token: 0x17000B46 RID: 2886
		// (get) Token: 0x060047A2 RID: 18338 RVA: 0x00103026 File Offset: 0x00101226
		public override string Namespace
		{
			get
			{
				return this.typeImpl.Namespace;
			}
		}

		// Token: 0x17000B47 RID: 2887
		// (get) Token: 0x060047A3 RID: 18339 RVA: 0x00103033 File Offset: 0x00101233
		public override string AssemblyQualifiedName
		{
			get
			{
				return this.typeImpl.AssemblyQualifiedName;
			}
		}

		// Token: 0x17000B48 RID: 2888
		// (get) Token: 0x060047A4 RID: 18340 RVA: 0x00103040 File Offset: 0x00101240
		public override Type BaseType
		{
			get
			{
				return this.typeImpl.BaseType;
			}
		}

		// Token: 0x060047A5 RID: 18341 RVA: 0x0010304D File Offset: 0x0010124D
		protected override ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			return this.typeImpl.GetConstructor(bindingAttr, binder, callConvention, types, modifiers);
		}

		// Token: 0x060047A6 RID: 18342 RVA: 0x00103061 File Offset: 0x00101261
		[ComVisible(true)]
		public override ConstructorInfo[] GetConstructors(BindingFlags bindingAttr)
		{
			return this.typeImpl.GetConstructors(bindingAttr);
		}

		// Token: 0x060047A7 RID: 18343 RVA: 0x0010306F File Offset: 0x0010126F
		protected override MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			if (types == null)
			{
				return this.typeImpl.GetMethod(name, bindingAttr);
			}
			return this.typeImpl.GetMethod(name, bindingAttr, binder, callConvention, types, modifiers);
		}

		// Token: 0x060047A8 RID: 18344 RVA: 0x00103097 File Offset: 0x00101297
		public override MethodInfo[] GetMethods(BindingFlags bindingAttr)
		{
			return this.typeImpl.GetMethods(bindingAttr);
		}

		// Token: 0x060047A9 RID: 18345 RVA: 0x001030A5 File Offset: 0x001012A5
		public override FieldInfo GetField(string name, BindingFlags bindingAttr)
		{
			return this.typeImpl.GetField(name, bindingAttr);
		}

		// Token: 0x060047AA RID: 18346 RVA: 0x001030B4 File Offset: 0x001012B4
		public override FieldInfo[] GetFields(BindingFlags bindingAttr)
		{
			return this.typeImpl.GetFields(bindingAttr);
		}

		// Token: 0x060047AB RID: 18347 RVA: 0x001030C2 File Offset: 0x001012C2
		public override Type GetInterface(string name, bool ignoreCase)
		{
			return this.typeImpl.GetInterface(name, ignoreCase);
		}

		// Token: 0x060047AC RID: 18348 RVA: 0x001030D1 File Offset: 0x001012D1
		public override Type[] GetInterfaces()
		{
			return this.typeImpl.GetInterfaces();
		}

		// Token: 0x060047AD RID: 18349 RVA: 0x001030DE File Offset: 0x001012DE
		public override EventInfo GetEvent(string name, BindingFlags bindingAttr)
		{
			return this.typeImpl.GetEvent(name, bindingAttr);
		}

		// Token: 0x060047AE RID: 18350 RVA: 0x001030ED File Offset: 0x001012ED
		public override EventInfo[] GetEvents()
		{
			return this.typeImpl.GetEvents();
		}

		// Token: 0x060047AF RID: 18351 RVA: 0x001030FA File Offset: 0x001012FA
		protected override PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers)
		{
			if (returnType == null && types == null)
			{
				return this.typeImpl.GetProperty(name, bindingAttr);
			}
			return this.typeImpl.GetProperty(name, bindingAttr, binder, returnType, types, modifiers);
		}

		// Token: 0x060047B0 RID: 18352 RVA: 0x0010312C File Offset: 0x0010132C
		public override PropertyInfo[] GetProperties(BindingFlags bindingAttr)
		{
			return this.typeImpl.GetProperties(bindingAttr);
		}

		// Token: 0x060047B1 RID: 18353 RVA: 0x0010313A File Offset: 0x0010133A
		public override EventInfo[] GetEvents(BindingFlags bindingAttr)
		{
			return this.typeImpl.GetEvents(bindingAttr);
		}

		// Token: 0x060047B2 RID: 18354 RVA: 0x00103148 File Offset: 0x00101348
		public override Type[] GetNestedTypes(BindingFlags bindingAttr)
		{
			return this.typeImpl.GetNestedTypes(bindingAttr);
		}

		// Token: 0x060047B3 RID: 18355 RVA: 0x00103156 File Offset: 0x00101356
		public override Type GetNestedType(string name, BindingFlags bindingAttr)
		{
			return this.typeImpl.GetNestedType(name, bindingAttr);
		}

		// Token: 0x060047B4 RID: 18356 RVA: 0x00103165 File Offset: 0x00101365
		public override MemberInfo[] GetMember(string name, MemberTypes type, BindingFlags bindingAttr)
		{
			return this.typeImpl.GetMember(name, type, bindingAttr);
		}

		// Token: 0x060047B5 RID: 18357 RVA: 0x00103175 File Offset: 0x00101375
		public override MemberInfo[] GetMembers(BindingFlags bindingAttr)
		{
			return this.typeImpl.GetMembers(bindingAttr);
		}

		// Token: 0x060047B6 RID: 18358 RVA: 0x00103183 File Offset: 0x00101383
		protected override TypeAttributes GetAttributeFlagsImpl()
		{
			return this.typeImpl.Attributes;
		}

		// Token: 0x060047B7 RID: 18359 RVA: 0x00103190 File Offset: 0x00101390
		protected override bool IsArrayImpl()
		{
			return this.typeImpl.IsArray;
		}

		// Token: 0x060047B8 RID: 18360 RVA: 0x0010319D File Offset: 0x0010139D
		protected override bool IsPrimitiveImpl()
		{
			return this.typeImpl.IsPrimitive;
		}

		// Token: 0x060047B9 RID: 18361 RVA: 0x001031AA File Offset: 0x001013AA
		protected override bool IsByRefImpl()
		{
			return this.typeImpl.IsByRef;
		}

		// Token: 0x060047BA RID: 18362 RVA: 0x001031B7 File Offset: 0x001013B7
		protected override bool IsPointerImpl()
		{
			return this.typeImpl.IsPointer;
		}

		// Token: 0x060047BB RID: 18363 RVA: 0x001031C4 File Offset: 0x001013C4
		protected override bool IsValueTypeImpl()
		{
			return this.typeImpl.IsValueType;
		}

		// Token: 0x060047BC RID: 18364 RVA: 0x001031D1 File Offset: 0x001013D1
		protected override bool IsCOMObjectImpl()
		{
			return this.typeImpl.IsCOMObject;
		}

		// Token: 0x17000B49 RID: 2889
		// (get) Token: 0x060047BD RID: 18365 RVA: 0x001031DE File Offset: 0x001013DE
		public override bool IsConstructedGenericType
		{
			get
			{
				return this.typeImpl.IsConstructedGenericType;
			}
		}

		// Token: 0x060047BE RID: 18366 RVA: 0x001031EB File Offset: 0x001013EB
		public override Type GetElementType()
		{
			return this.typeImpl.GetElementType();
		}

		// Token: 0x060047BF RID: 18367 RVA: 0x001031F8 File Offset: 0x001013F8
		protected override bool HasElementTypeImpl()
		{
			return this.typeImpl.HasElementType;
		}

		// Token: 0x17000B4A RID: 2890
		// (get) Token: 0x060047C0 RID: 18368 RVA: 0x00103205 File Offset: 0x00101405
		public override Type UnderlyingSystemType
		{
			get
			{
				return this.typeImpl.UnderlyingSystemType;
			}
		}

		// Token: 0x060047C1 RID: 18369 RVA: 0x00103212 File Offset: 0x00101412
		public override object[] GetCustomAttributes(bool inherit)
		{
			return this.typeImpl.GetCustomAttributes(inherit);
		}

		// Token: 0x060047C2 RID: 18370 RVA: 0x00103220 File Offset: 0x00101420
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return this.typeImpl.GetCustomAttributes(attributeType, inherit);
		}

		// Token: 0x060047C3 RID: 18371 RVA: 0x0010322F File Offset: 0x0010142F
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return this.typeImpl.IsDefined(attributeType, inherit);
		}

		// Token: 0x060047C4 RID: 18372 RVA: 0x0010323E File Offset: 0x0010143E
		[ComVisible(true)]
		public override InterfaceMapping GetInterfaceMap(Type interfaceType)
		{
			return this.typeImpl.GetInterfaceMap(interfaceType);
		}

		// Token: 0x04001D86 RID: 7558
		protected Type typeImpl;
	}
}
