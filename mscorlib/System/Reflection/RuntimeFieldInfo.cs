using System;
using System.Collections.Generic;
using System.Runtime.Remoting.Metadata;
using System.Runtime.Serialization;
using System.Security;
using System.Threading;

namespace System.Reflection
{
	// Token: 0x020005B9 RID: 1465
	[Serializable]
	internal abstract class RuntimeFieldInfo : FieldInfo, ISerializable
	{
		// Token: 0x060044E6 RID: 17638 RVA: 0x000FCF57 File Offset: 0x000FB157
		protected RuntimeFieldInfo()
		{
		}

		// Token: 0x060044E7 RID: 17639 RVA: 0x000FCF5F File Offset: 0x000FB15F
		protected RuntimeFieldInfo(RuntimeType.RuntimeTypeCache reflectedTypeCache, RuntimeType declaringType, BindingFlags bindingFlags)
		{
			this.m_bindingFlags = bindingFlags;
			this.m_declaringType = declaringType;
			this.m_reflectedTypeCache = reflectedTypeCache;
		}

		// Token: 0x17000A6B RID: 2667
		// (get) Token: 0x060044E8 RID: 17640 RVA: 0x000FCF7C File Offset: 0x000FB17C
		internal RemotingFieldCachedData RemotingCache
		{
			get
			{
				RemotingFieldCachedData remotingFieldCachedData = this.m_cachedData;
				if (remotingFieldCachedData == null)
				{
					remotingFieldCachedData = new RemotingFieldCachedData(this);
					RemotingFieldCachedData remotingFieldCachedData2 = Interlocked.CompareExchange<RemotingFieldCachedData>(ref this.m_cachedData, remotingFieldCachedData, null);
					if (remotingFieldCachedData2 != null)
					{
						remotingFieldCachedData = remotingFieldCachedData2;
					}
				}
				return remotingFieldCachedData;
			}
		}

		// Token: 0x17000A6C RID: 2668
		// (get) Token: 0x060044E9 RID: 17641 RVA: 0x000FCFAE File Offset: 0x000FB1AE
		internal BindingFlags BindingFlags
		{
			get
			{
				return this.m_bindingFlags;
			}
		}

		// Token: 0x17000A6D RID: 2669
		// (get) Token: 0x060044EA RID: 17642 RVA: 0x000FCFB6 File Offset: 0x000FB1B6
		private RuntimeType ReflectedTypeInternal
		{
			get
			{
				return this.m_reflectedTypeCache.GetRuntimeType();
			}
		}

		// Token: 0x060044EB RID: 17643 RVA: 0x000FCFC3 File Offset: 0x000FB1C3
		internal RuntimeType GetDeclaringTypeInternal()
		{
			return this.m_declaringType;
		}

		// Token: 0x060044EC RID: 17644 RVA: 0x000FCFCB File Offset: 0x000FB1CB
		internal RuntimeType GetRuntimeType()
		{
			return this.m_declaringType;
		}

		// Token: 0x060044ED RID: 17645
		internal abstract RuntimeModule GetRuntimeModule();

		// Token: 0x17000A6E RID: 2670
		// (get) Token: 0x060044EE RID: 17646 RVA: 0x000FCFD3 File Offset: 0x000FB1D3
		public override MemberTypes MemberType
		{
			get
			{
				return MemberTypes.Field;
			}
		}

		// Token: 0x17000A6F RID: 2671
		// (get) Token: 0x060044EF RID: 17647 RVA: 0x000FCFD6 File Offset: 0x000FB1D6
		public override Type ReflectedType
		{
			get
			{
				if (!this.m_reflectedTypeCache.IsGlobal)
				{
					return this.ReflectedTypeInternal;
				}
				return null;
			}
		}

		// Token: 0x17000A70 RID: 2672
		// (get) Token: 0x060044F0 RID: 17648 RVA: 0x000FCFED File Offset: 0x000FB1ED
		public override Type DeclaringType
		{
			get
			{
				if (!this.m_reflectedTypeCache.IsGlobal)
				{
					return this.m_declaringType;
				}
				return null;
			}
		}

		// Token: 0x17000A71 RID: 2673
		// (get) Token: 0x060044F1 RID: 17649 RVA: 0x000FD004 File Offset: 0x000FB204
		public override Module Module
		{
			get
			{
				return this.GetRuntimeModule();
			}
		}

		// Token: 0x060044F2 RID: 17650 RVA: 0x000FD00C File Offset: 0x000FB20C
		public override string ToString()
		{
			if (CompatibilitySwitches.IsAppEarlierThanWindowsPhone8)
			{
				return this.FieldType.ToString() + " " + this.Name;
			}
			return this.FieldType.FormatTypeName() + " " + this.Name;
		}

		// Token: 0x060044F3 RID: 17651 RVA: 0x000FD04C File Offset: 0x000FB24C
		public override object[] GetCustomAttributes(bool inherit)
		{
			return CustomAttribute.GetCustomAttributes(this, typeof(object) as RuntimeType);
		}

		// Token: 0x060044F4 RID: 17652 RVA: 0x000FD064 File Offset: 0x000FB264
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			if (attributeType == null)
			{
				throw new ArgumentNullException("attributeType");
			}
			RuntimeType runtimeType = attributeType.UnderlyingSystemType as RuntimeType;
			if (runtimeType == null)
			{
				throw new ArgumentException(Environment.GetResourceString("Arg_MustBeType"), "attributeType");
			}
			return CustomAttribute.GetCustomAttributes(this, runtimeType);
		}

		// Token: 0x060044F5 RID: 17653 RVA: 0x000FD0B8 File Offset: 0x000FB2B8
		[SecuritySafeCritical]
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			if (attributeType == null)
			{
				throw new ArgumentNullException("attributeType");
			}
			RuntimeType runtimeType = attributeType.UnderlyingSystemType as RuntimeType;
			if (runtimeType == null)
			{
				throw new ArgumentException(Environment.GetResourceString("Arg_MustBeType"), "attributeType");
			}
			return CustomAttribute.IsDefined(this, runtimeType);
		}

		// Token: 0x060044F6 RID: 17654 RVA: 0x000FD10A File Offset: 0x000FB30A
		public override IList<CustomAttributeData> GetCustomAttributesData()
		{
			return CustomAttributeData.GetCustomAttributesInternal(this);
		}

		// Token: 0x060044F7 RID: 17655 RVA: 0x000FD112 File Offset: 0x000FB312
		[SecurityCritical]
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			MemberInfoSerializationHolder.GetSerializationInfo(info, this.Name, this.ReflectedTypeInternal, this.ToString(), MemberTypes.Field);
		}

		// Token: 0x04001BFD RID: 7165
		private BindingFlags m_bindingFlags;

		// Token: 0x04001BFE RID: 7166
		protected RuntimeType.RuntimeTypeCache m_reflectedTypeCache;

		// Token: 0x04001BFF RID: 7167
		protected RuntimeType m_declaringType;

		// Token: 0x04001C00 RID: 7168
		private RemotingFieldCachedData m_cachedData;
	}
}
