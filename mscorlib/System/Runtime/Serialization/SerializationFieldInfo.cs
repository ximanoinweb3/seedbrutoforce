using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.Remoting.Metadata;
using System.Security;
using System.Threading;

namespace System.Runtime.Serialization
{
	// Token: 0x02000713 RID: 1811
	internal sealed class SerializationFieldInfo : FieldInfo
	{
		// Token: 0x17000D5E RID: 3422
		// (get) Token: 0x060050B0 RID: 20656 RVA: 0x0011B3E3 File Offset: 0x001195E3
		public override Module Module
		{
			get
			{
				return this.m_field.Module;
			}
		}

		// Token: 0x17000D5F RID: 3423
		// (get) Token: 0x060050B1 RID: 20657 RVA: 0x0011B3F0 File Offset: 0x001195F0
		public override int MetadataToken
		{
			get
			{
				return this.m_field.MetadataToken;
			}
		}

		// Token: 0x060050B2 RID: 20658 RVA: 0x0011B3FD File Offset: 0x001195FD
		internal SerializationFieldInfo(RuntimeFieldInfo field, string namePrefix)
		{
			this.m_field = field;
			this.m_serializationName = namePrefix + "+" + this.m_field.Name;
		}

		// Token: 0x17000D60 RID: 3424
		// (get) Token: 0x060050B3 RID: 20659 RVA: 0x0011B428 File Offset: 0x00119628
		public override string Name
		{
			get
			{
				return this.m_serializationName;
			}
		}

		// Token: 0x17000D61 RID: 3425
		// (get) Token: 0x060050B4 RID: 20660 RVA: 0x0011B430 File Offset: 0x00119630
		public override Type DeclaringType
		{
			get
			{
				return this.m_field.DeclaringType;
			}
		}

		// Token: 0x17000D62 RID: 3426
		// (get) Token: 0x060050B5 RID: 20661 RVA: 0x0011B43D File Offset: 0x0011963D
		public override Type ReflectedType
		{
			get
			{
				return this.m_field.ReflectedType;
			}
		}

		// Token: 0x060050B6 RID: 20662 RVA: 0x0011B44A File Offset: 0x0011964A
		public override object[] GetCustomAttributes(bool inherit)
		{
			return this.m_field.GetCustomAttributes(inherit);
		}

		// Token: 0x060050B7 RID: 20663 RVA: 0x0011B458 File Offset: 0x00119658
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return this.m_field.GetCustomAttributes(attributeType, inherit);
		}

		// Token: 0x060050B8 RID: 20664 RVA: 0x0011B467 File Offset: 0x00119667
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return this.m_field.IsDefined(attributeType, inherit);
		}

		// Token: 0x17000D63 RID: 3427
		// (get) Token: 0x060050B9 RID: 20665 RVA: 0x0011B476 File Offset: 0x00119676
		public override Type FieldType
		{
			get
			{
				return this.m_field.FieldType;
			}
		}

		// Token: 0x060050BA RID: 20666 RVA: 0x0011B483 File Offset: 0x00119683
		public override object GetValue(object obj)
		{
			return this.m_field.GetValue(obj);
		}

		// Token: 0x060050BB RID: 20667 RVA: 0x0011B494 File Offset: 0x00119694
		[SecurityCritical]
		internal object InternalGetValue(object obj)
		{
			RtFieldInfo rtFieldInfo = this.m_field as RtFieldInfo;
			if (rtFieldInfo != null)
			{
				rtFieldInfo.CheckConsistency(obj);
				return rtFieldInfo.UnsafeGetValue(obj);
			}
			return this.m_field.GetValue(obj);
		}

		// Token: 0x060050BC RID: 20668 RVA: 0x0011B4D1 File Offset: 0x001196D1
		public override void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture)
		{
			this.m_field.SetValue(obj, value, invokeAttr, binder, culture);
		}

		// Token: 0x060050BD RID: 20669 RVA: 0x0011B4E8 File Offset: 0x001196E8
		[SecurityCritical]
		internal void InternalSetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture)
		{
			RtFieldInfo rtFieldInfo = this.m_field as RtFieldInfo;
			if (rtFieldInfo != null)
			{
				rtFieldInfo.CheckConsistency(obj);
				rtFieldInfo.UnsafeSetValue(obj, value, invokeAttr, binder, culture);
				return;
			}
			this.m_field.SetValue(obj, value, invokeAttr, binder, culture);
		}

		// Token: 0x17000D64 RID: 3428
		// (get) Token: 0x060050BE RID: 20670 RVA: 0x0011B531 File Offset: 0x00119731
		internal RuntimeFieldInfo FieldInfo
		{
			get
			{
				return this.m_field;
			}
		}

		// Token: 0x17000D65 RID: 3429
		// (get) Token: 0x060050BF RID: 20671 RVA: 0x0011B539 File Offset: 0x00119739
		public override RuntimeFieldHandle FieldHandle
		{
			get
			{
				return this.m_field.FieldHandle;
			}
		}

		// Token: 0x17000D66 RID: 3430
		// (get) Token: 0x060050C0 RID: 20672 RVA: 0x0011B546 File Offset: 0x00119746
		public override FieldAttributes Attributes
		{
			get
			{
				return this.m_field.Attributes;
			}
		}

		// Token: 0x17000D67 RID: 3431
		// (get) Token: 0x060050C1 RID: 20673 RVA: 0x0011B554 File Offset: 0x00119754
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

		// Token: 0x0400238A RID: 9098
		internal const string FakeNameSeparatorString = "+";

		// Token: 0x0400238B RID: 9099
		private RuntimeFieldInfo m_field;

		// Token: 0x0400238C RID: 9100
		private string m_serializationName;

		// Token: 0x0400238D RID: 9101
		private RemotingFieldCachedData m_cachedData;
	}
}
