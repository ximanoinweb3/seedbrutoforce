using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Reflection
{
	// Token: 0x020005D4 RID: 1492
	[ClassInterface(ClassInterfaceType.None)]
	[ComDefaultInterface(typeof(_MemberInfo))]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[Serializable]
	public abstract class MemberInfo : ICustomAttributeProvider, _MemberInfo
	{
		// Token: 0x060045AF RID: 17839 RVA: 0x000FE515 File Offset: 0x000FC715
		internal virtual bool CacheEquals(object o)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000A9C RID: 2716
		// (get) Token: 0x060045B0 RID: 17840
		public abstract MemberTypes MemberType { get; }

		// Token: 0x17000A9D RID: 2717
		// (get) Token: 0x060045B1 RID: 17841
		[__DynamicallyInvokable]
		public abstract string Name { [__DynamicallyInvokable] get; }

		// Token: 0x17000A9E RID: 2718
		// (get) Token: 0x060045B2 RID: 17842
		[__DynamicallyInvokable]
		public abstract Type DeclaringType { [__DynamicallyInvokable] get; }

		// Token: 0x17000A9F RID: 2719
		// (get) Token: 0x060045B3 RID: 17843
		[__DynamicallyInvokable]
		public abstract Type ReflectedType { [__DynamicallyInvokable] get; }

		// Token: 0x17000AA0 RID: 2720
		// (get) Token: 0x060045B4 RID: 17844 RVA: 0x000FE51C File Offset: 0x000FC71C
		[__DynamicallyInvokable]
		public virtual IEnumerable<CustomAttributeData> CustomAttributes
		{
			[__DynamicallyInvokable]
			get
			{
				return this.GetCustomAttributesData();
			}
		}

		// Token: 0x060045B5 RID: 17845
		[__DynamicallyInvokable]
		public abstract object[] GetCustomAttributes(bool inherit);

		// Token: 0x060045B6 RID: 17846
		[__DynamicallyInvokable]
		public abstract object[] GetCustomAttributes(Type attributeType, bool inherit);

		// Token: 0x060045B7 RID: 17847
		[__DynamicallyInvokable]
		public abstract bool IsDefined(Type attributeType, bool inherit);

		// Token: 0x060045B8 RID: 17848 RVA: 0x000FE524 File Offset: 0x000FC724
		public virtual IList<CustomAttributeData> GetCustomAttributesData()
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000AA1 RID: 2721
		// (get) Token: 0x060045B9 RID: 17849 RVA: 0x000FE52B File Offset: 0x000FC72B
		public virtual int MetadataToken
		{
			get
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17000AA2 RID: 2722
		// (get) Token: 0x060045BA RID: 17850 RVA: 0x000FE532 File Offset: 0x000FC732
		[__DynamicallyInvokable]
		public virtual Module Module
		{
			[__DynamicallyInvokable]
			get
			{
				if (this is Type)
				{
					return ((Type)this).Module;
				}
				throw new NotImplementedException();
			}
		}

		// Token: 0x060045BB RID: 17851 RVA: 0x000FE550 File Offset: 0x000FC750
		[__DynamicallyInvokable]
		public static bool operator ==(MemberInfo left, MemberInfo right)
		{
			if (left == right)
			{
				return true;
			}
			if (left == null || right == null)
			{
				return false;
			}
			Type left2;
			Type right2;
			if ((left2 = (left as Type)) != null && (right2 = (right as Type)) != null)
			{
				return left2 == right2;
			}
			MethodBase left3;
			MethodBase right3;
			if ((left3 = (left as MethodBase)) != null && (right3 = (right as MethodBase)) != null)
			{
				return left3 == right3;
			}
			FieldInfo left4;
			FieldInfo right4;
			if ((left4 = (left as FieldInfo)) != null && (right4 = (right as FieldInfo)) != null)
			{
				return left4 == right4;
			}
			EventInfo left5;
			EventInfo right5;
			if ((left5 = (left as EventInfo)) != null && (right5 = (right as EventInfo)) != null)
			{
				return left5 == right5;
			}
			PropertyInfo left6;
			PropertyInfo right6;
			return (left6 = (left as PropertyInfo)) != null && (right6 = (right as PropertyInfo)) != null && left6 == right6;
		}

		// Token: 0x060045BC RID: 17852 RVA: 0x000FE640 File Offset: 0x000FC840
		[__DynamicallyInvokable]
		public static bool operator !=(MemberInfo left, MemberInfo right)
		{
			return !(left == right);
		}

		// Token: 0x060045BD RID: 17853 RVA: 0x000FE64C File Offset: 0x000FC84C
		[__DynamicallyInvokable]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		// Token: 0x060045BE RID: 17854 RVA: 0x000FE655 File Offset: 0x000FC855
		[__DynamicallyInvokable]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x060045BF RID: 17855 RVA: 0x000FE65D File Offset: 0x000FC85D
		Type _MemberInfo.GetType()
		{
			return base.GetType();
		}

		// Token: 0x060045C0 RID: 17856 RVA: 0x000FE665 File Offset: 0x000FC865
		void _MemberInfo.GetTypeInfoCount(out uint pcTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060045C1 RID: 17857 RVA: 0x000FE66C File Offset: 0x000FC86C
		void _MemberInfo.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060045C2 RID: 17858 RVA: 0x000FE673 File Offset: 0x000FC873
		void _MemberInfo.GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060045C3 RID: 17859 RVA: 0x000FE67A File Offset: 0x000FC87A
		void _MemberInfo.Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr)
		{
			throw new NotImplementedException();
		}
	}
}
