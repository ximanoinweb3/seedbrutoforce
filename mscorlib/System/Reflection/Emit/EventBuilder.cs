using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;

namespace System.Reflection.Emit
{
	// Token: 0x0200060C RID: 1548
	[ClassInterface(ClassInterfaceType.None)]
	[ComDefaultInterface(typeof(_EventBuilder))]
	[ComVisible(true)]
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class EventBuilder : _EventBuilder
	{
		// Token: 0x0600493A RID: 18746 RVA: 0x00108903 File Offset: 0x00106B03
		private EventBuilder()
		{
		}

		// Token: 0x0600493B RID: 18747 RVA: 0x0010890B File Offset: 0x00106B0B
		internal EventBuilder(ModuleBuilder mod, string name, EventAttributes attr, TypeBuilder type, EventToken evToken)
		{
			this.m_name = name;
			this.m_module = mod;
			this.m_attributes = attr;
			this.m_evToken = evToken;
			this.m_type = type;
		}

		// Token: 0x0600493C RID: 18748 RVA: 0x00108938 File Offset: 0x00106B38
		public EventToken GetEventToken()
		{
			return this.m_evToken;
		}

		// Token: 0x0600493D RID: 18749 RVA: 0x00108940 File Offset: 0x00106B40
		[SecurityCritical]
		private void SetMethodSemantics(MethodBuilder mdBuilder, MethodSemanticsAttributes semantics)
		{
			if (mdBuilder == null)
			{
				throw new ArgumentNullException("mdBuilder");
			}
			this.m_type.ThrowIfCreated();
			TypeBuilder.DefineMethodSemantics(this.m_module.GetNativeHandle(), this.m_evToken.Token, semantics, mdBuilder.GetToken().Token);
		}

		// Token: 0x0600493E RID: 18750 RVA: 0x00108996 File Offset: 0x00106B96
		[SecuritySafeCritical]
		public void SetAddOnMethod(MethodBuilder mdBuilder)
		{
			this.SetMethodSemantics(mdBuilder, MethodSemanticsAttributes.AddOn);
		}

		// Token: 0x0600493F RID: 18751 RVA: 0x001089A0 File Offset: 0x00106BA0
		[SecuritySafeCritical]
		public void SetRemoveOnMethod(MethodBuilder mdBuilder)
		{
			this.SetMethodSemantics(mdBuilder, MethodSemanticsAttributes.RemoveOn);
		}

		// Token: 0x06004940 RID: 18752 RVA: 0x001089AB File Offset: 0x00106BAB
		[SecuritySafeCritical]
		public void SetRaiseMethod(MethodBuilder mdBuilder)
		{
			this.SetMethodSemantics(mdBuilder, MethodSemanticsAttributes.Fire);
		}

		// Token: 0x06004941 RID: 18753 RVA: 0x001089B6 File Offset: 0x00106BB6
		[SecuritySafeCritical]
		public void AddOtherMethod(MethodBuilder mdBuilder)
		{
			this.SetMethodSemantics(mdBuilder, MethodSemanticsAttributes.Other);
		}

		// Token: 0x06004942 RID: 18754 RVA: 0x001089C0 File Offset: 0x00106BC0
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
			this.m_type.ThrowIfCreated();
			TypeBuilder.DefineCustomAttribute(this.m_module, this.m_evToken.Token, this.m_module.GetConstructorToken(con).Token, binaryAttribute, false, false);
		}

		// Token: 0x06004943 RID: 18755 RVA: 0x00108A27 File Offset: 0x00106C27
		[SecuritySafeCritical]
		public void SetCustomAttribute(CustomAttributeBuilder customBuilder)
		{
			if (customBuilder == null)
			{
				throw new ArgumentNullException("customBuilder");
			}
			this.m_type.ThrowIfCreated();
			customBuilder.CreateCustomAttribute(this.m_module, this.m_evToken.Token);
		}

		// Token: 0x06004944 RID: 18756 RVA: 0x00108A59 File Offset: 0x00106C59
		void _EventBuilder.GetTypeInfoCount(out uint pcTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004945 RID: 18757 RVA: 0x00108A60 File Offset: 0x00106C60
		void _EventBuilder.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004946 RID: 18758 RVA: 0x00108A67 File Offset: 0x00106C67
		void _EventBuilder.GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004947 RID: 18759 RVA: 0x00108A6E File Offset: 0x00106C6E
		void _EventBuilder.Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr)
		{
			throw new NotImplementedException();
		}

		// Token: 0x04001DF3 RID: 7667
		private string m_name;

		// Token: 0x04001DF4 RID: 7668
		private EventToken m_evToken;

		// Token: 0x04001DF5 RID: 7669
		private ModuleBuilder m_module;

		// Token: 0x04001DF6 RID: 7670
		private EventAttributes m_attributes;

		// Token: 0x04001DF7 RID: 7671
		private TypeBuilder m_type;
	}
}
