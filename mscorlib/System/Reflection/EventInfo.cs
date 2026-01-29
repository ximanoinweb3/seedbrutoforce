using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Security.Permissions;

namespace System.Reflection
{
	// Token: 0x020005B5 RID: 1461
	[ClassInterface(ClassInterfaceType.None)]
	[ComDefaultInterface(typeof(_EventInfo))]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[Serializable]
	public abstract class EventInfo : MemberInfo, _EventInfo
	{
		// Token: 0x0600448D RID: 17549 RVA: 0x000FC7A1 File Offset: 0x000FA9A1
		[__DynamicallyInvokable]
		public static bool operator ==(EventInfo left, EventInfo right)
		{
			return left == right || (left != null && right != null && !(left is RuntimeEventInfo) && !(right is RuntimeEventInfo) && left.Equals(right));
		}

		// Token: 0x0600448E RID: 17550 RVA: 0x000FC7C8 File Offset: 0x000FA9C8
		[__DynamicallyInvokable]
		public static bool operator !=(EventInfo left, EventInfo right)
		{
			return !(left == right);
		}

		// Token: 0x0600448F RID: 17551 RVA: 0x000FC7D4 File Offset: 0x000FA9D4
		[__DynamicallyInvokable]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		// Token: 0x06004490 RID: 17552 RVA: 0x000FC7DD File Offset: 0x000FA9DD
		[__DynamicallyInvokable]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x17000A47 RID: 2631
		// (get) Token: 0x06004491 RID: 17553 RVA: 0x000FC7E5 File Offset: 0x000FA9E5
		public override MemberTypes MemberType
		{
			get
			{
				return MemberTypes.Event;
			}
		}

		// Token: 0x06004492 RID: 17554 RVA: 0x000FC7E8 File Offset: 0x000FA9E8
		public virtual MethodInfo[] GetOtherMethods(bool nonPublic)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004493 RID: 17555
		[__DynamicallyInvokable]
		public abstract MethodInfo GetAddMethod(bool nonPublic);

		// Token: 0x06004494 RID: 17556
		[__DynamicallyInvokable]
		public abstract MethodInfo GetRemoveMethod(bool nonPublic);

		// Token: 0x06004495 RID: 17557
		[__DynamicallyInvokable]
		public abstract MethodInfo GetRaiseMethod(bool nonPublic);

		// Token: 0x17000A48 RID: 2632
		// (get) Token: 0x06004496 RID: 17558
		[__DynamicallyInvokable]
		public abstract EventAttributes Attributes { [__DynamicallyInvokable] get; }

		// Token: 0x17000A49 RID: 2633
		// (get) Token: 0x06004497 RID: 17559 RVA: 0x000FC7EF File Offset: 0x000FA9EF
		[__DynamicallyInvokable]
		public virtual MethodInfo AddMethod
		{
			[__DynamicallyInvokable]
			get
			{
				return this.GetAddMethod(true);
			}
		}

		// Token: 0x17000A4A RID: 2634
		// (get) Token: 0x06004498 RID: 17560 RVA: 0x000FC7F8 File Offset: 0x000FA9F8
		[__DynamicallyInvokable]
		public virtual MethodInfo RemoveMethod
		{
			[__DynamicallyInvokable]
			get
			{
				return this.GetRemoveMethod(true);
			}
		}

		// Token: 0x17000A4B RID: 2635
		// (get) Token: 0x06004499 RID: 17561 RVA: 0x000FC801 File Offset: 0x000FAA01
		[__DynamicallyInvokable]
		public virtual MethodInfo RaiseMethod
		{
			[__DynamicallyInvokable]
			get
			{
				return this.GetRaiseMethod(true);
			}
		}

		// Token: 0x0600449A RID: 17562 RVA: 0x000FC80A File Offset: 0x000FAA0A
		public MethodInfo[] GetOtherMethods()
		{
			return this.GetOtherMethods(false);
		}

		// Token: 0x0600449B RID: 17563 RVA: 0x000FC813 File Offset: 0x000FAA13
		[__DynamicallyInvokable]
		public MethodInfo GetAddMethod()
		{
			return this.GetAddMethod(false);
		}

		// Token: 0x0600449C RID: 17564 RVA: 0x000FC81C File Offset: 0x000FAA1C
		[__DynamicallyInvokable]
		public MethodInfo GetRemoveMethod()
		{
			return this.GetRemoveMethod(false);
		}

		// Token: 0x0600449D RID: 17565 RVA: 0x000FC825 File Offset: 0x000FAA25
		[__DynamicallyInvokable]
		public MethodInfo GetRaiseMethod()
		{
			return this.GetRaiseMethod(false);
		}

		// Token: 0x0600449E RID: 17566 RVA: 0x000FC830 File Offset: 0x000FAA30
		[DebuggerStepThrough]
		[DebuggerHidden]
		[__DynamicallyInvokable]
		public virtual void AddEventHandler(object target, Delegate handler)
		{
			MethodInfo addMethod = this.GetAddMethod();
			if (addMethod == null)
			{
				throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_NoPublicAddMethod"));
			}
			if (addMethod.ReturnType == typeof(EventRegistrationToken))
			{
				throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_NotSupportedOnWinRTEvent"));
			}
			addMethod.Invoke(target, new object[]
			{
				handler
			});
		}

		// Token: 0x0600449F RID: 17567 RVA: 0x000FC898 File Offset: 0x000FAA98
		[DebuggerStepThrough]
		[DebuggerHidden]
		[__DynamicallyInvokable]
		public virtual void RemoveEventHandler(object target, Delegate handler)
		{
			MethodInfo removeMethod = this.GetRemoveMethod();
			if (removeMethod == null)
			{
				throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_NoPublicRemoveMethod"));
			}
			ParameterInfo[] parametersNoCopy = removeMethod.GetParametersNoCopy();
			if (parametersNoCopy[0].ParameterType == typeof(EventRegistrationToken))
			{
				throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_NotSupportedOnWinRTEvent"));
			}
			removeMethod.Invoke(target, new object[]
			{
				handler
			});
		}

		// Token: 0x17000A4C RID: 2636
		// (get) Token: 0x060044A0 RID: 17568 RVA: 0x000FC908 File Offset: 0x000FAB08
		[__DynamicallyInvokable]
		public virtual Type EventHandlerType
		{
			[__DynamicallyInvokable]
			get
			{
				MethodInfo addMethod = this.GetAddMethod(true);
				ParameterInfo[] parametersNoCopy = addMethod.GetParametersNoCopy();
				Type typeFromHandle = typeof(Delegate);
				for (int i = 0; i < parametersNoCopy.Length; i++)
				{
					Type parameterType = parametersNoCopy[i].ParameterType;
					if (parameterType.IsSubclassOf(typeFromHandle))
					{
						return parameterType;
					}
				}
				return null;
			}
		}

		// Token: 0x17000A4D RID: 2637
		// (get) Token: 0x060044A1 RID: 17569 RVA: 0x000FC955 File Offset: 0x000FAB55
		[__DynamicallyInvokable]
		public bool IsSpecialName
		{
			[__DynamicallyInvokable]
			get
			{
				return (this.Attributes & EventAttributes.SpecialName) > EventAttributes.None;
			}
		}

		// Token: 0x17000A4E RID: 2638
		// (get) Token: 0x060044A2 RID: 17570 RVA: 0x000FC968 File Offset: 0x000FAB68
		[__DynamicallyInvokable]
		public virtual bool IsMulticast
		{
			[__DynamicallyInvokable]
			get
			{
				Type eventHandlerType = this.EventHandlerType;
				Type typeFromHandle = typeof(MulticastDelegate);
				return typeFromHandle.IsAssignableFrom(eventHandlerType);
			}
		}

		// Token: 0x060044A3 RID: 17571 RVA: 0x000FC98E File Offset: 0x000FAB8E
		Type _EventInfo.GetType()
		{
			return base.GetType();
		}

		// Token: 0x060044A4 RID: 17572 RVA: 0x000FC996 File Offset: 0x000FAB96
		void _EventInfo.GetTypeInfoCount(out uint pcTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060044A5 RID: 17573 RVA: 0x000FC99D File Offset: 0x000FAB9D
		void _EventInfo.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060044A6 RID: 17574 RVA: 0x000FC9A4 File Offset: 0x000FABA4
		void _EventInfo.GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060044A7 RID: 17575 RVA: 0x000FC9AB File Offset: 0x000FABAB
		void _EventInfo.Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr)
		{
			throw new NotImplementedException();
		}
	}
}
