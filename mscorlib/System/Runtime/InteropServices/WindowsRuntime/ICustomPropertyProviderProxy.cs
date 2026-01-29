using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009E2 RID: 2530
	internal class ICustomPropertyProviderProxy<T1, T2> : IGetProxyTarget, ICustomPropertyProvider, ICustomQueryInterface, IEnumerable, IBindableVector, IBindableIterable, IBindableVectorView
	{
		// Token: 0x06006460 RID: 25696 RVA: 0x00154AB4 File Offset: 0x00152CB4
		internal ICustomPropertyProviderProxy(object target, InterfaceForwardingSupport flags)
		{
			this._target = target;
			this._flags = flags;
		}

		// Token: 0x06006461 RID: 25697 RVA: 0x00154ACC File Offset: 0x00152CCC
		internal static object CreateInstance(object target)
		{
			InterfaceForwardingSupport interfaceForwardingSupport = InterfaceForwardingSupport.None;
			if (target is IList)
			{
				interfaceForwardingSupport |= InterfaceForwardingSupport.IBindableVector;
			}
			if (target is IList<!0>)
			{
				interfaceForwardingSupport |= InterfaceForwardingSupport.IVector;
			}
			if (target is IBindableVectorView)
			{
				interfaceForwardingSupport |= InterfaceForwardingSupport.IBindableVectorView;
			}
			if (target is IReadOnlyList<!1>)
			{
				interfaceForwardingSupport |= InterfaceForwardingSupport.IVectorView;
			}
			if (target is IEnumerable)
			{
				interfaceForwardingSupport |= InterfaceForwardingSupport.IBindableIterableOrIIterable;
			}
			return new ICustomPropertyProviderProxy<!0, !1>(target, interfaceForwardingSupport);
		}

		// Token: 0x06006462 RID: 25698 RVA: 0x00154B1F File Offset: 0x00152D1F
		ICustomProperty ICustomPropertyProvider.GetCustomProperty(string name)
		{
			return ICustomPropertyProviderImpl.CreateProperty(this._target, name);
		}

		// Token: 0x06006463 RID: 25699 RVA: 0x00154B2D File Offset: 0x00152D2D
		ICustomProperty ICustomPropertyProvider.GetIndexedProperty(string name, Type indexParameterType)
		{
			return ICustomPropertyProviderImpl.CreateIndexedProperty(this._target, name, indexParameterType);
		}

		// Token: 0x06006464 RID: 25700 RVA: 0x00154B3C File Offset: 0x00152D3C
		string ICustomPropertyProvider.GetStringRepresentation()
		{
			return IStringableHelper.ToString(this._target);
		}

		// Token: 0x17001159 RID: 4441
		// (get) Token: 0x06006465 RID: 25701 RVA: 0x00154B49 File Offset: 0x00152D49
		Type ICustomPropertyProvider.Type
		{
			get
			{
				return this._target.GetType();
			}
		}

		// Token: 0x06006466 RID: 25702 RVA: 0x00154B56 File Offset: 0x00152D56
		public override string ToString()
		{
			return IStringableHelper.ToString(this._target);
		}

		// Token: 0x06006467 RID: 25703 RVA: 0x00154B63 File Offset: 0x00152D63
		object IGetProxyTarget.GetTarget()
		{
			return this._target;
		}

		// Token: 0x06006468 RID: 25704 RVA: 0x00154B6C File Offset: 0x00152D6C
		[SecurityCritical]
		public CustomQueryInterfaceResult GetInterface([In] ref Guid iid, out IntPtr ppv)
		{
			ppv = IntPtr.Zero;
			if (iid == typeof(IBindableIterable).GUID && (this._flags & InterfaceForwardingSupport.IBindableIterableOrIIterable) == InterfaceForwardingSupport.None)
			{
				return CustomQueryInterfaceResult.Failed;
			}
			if (iid == typeof(IBindableVector).GUID && (this._flags & (InterfaceForwardingSupport.IBindableVector | InterfaceForwardingSupport.IVector)) == InterfaceForwardingSupport.None)
			{
				return CustomQueryInterfaceResult.Failed;
			}
			if (iid == typeof(IBindableVectorView).GUID && (this._flags & (InterfaceForwardingSupport.IBindableVectorView | InterfaceForwardingSupport.IVectorView)) == InterfaceForwardingSupport.None)
			{
				return CustomQueryInterfaceResult.Failed;
			}
			return CustomQueryInterfaceResult.NotHandled;
		}

		// Token: 0x06006469 RID: 25705 RVA: 0x00154BFB File Offset: 0x00152DFB
		public IEnumerator GetEnumerator()
		{
			return ((IEnumerable)this._target).GetEnumerator();
		}

		// Token: 0x0600646A RID: 25706 RVA: 0x00154C10 File Offset: 0x00152E10
		object IBindableVector.GetAt(uint index)
		{
			IBindableVector ibindableVectorNoThrow = this.GetIBindableVectorNoThrow();
			if (ibindableVectorNoThrow != null)
			{
				return ibindableVectorNoThrow.GetAt(index);
			}
			return this.GetVectorOfT().GetAt(index);
		}

		// Token: 0x1700115A RID: 4442
		// (get) Token: 0x0600646B RID: 25707 RVA: 0x00154C40 File Offset: 0x00152E40
		uint IBindableVector.Size
		{
			get
			{
				IBindableVector ibindableVectorNoThrow = this.GetIBindableVectorNoThrow();
				if (ibindableVectorNoThrow != null)
				{
					return ibindableVectorNoThrow.Size;
				}
				return this.GetVectorOfT().Size;
			}
		}

		// Token: 0x0600646C RID: 25708 RVA: 0x00154C6C File Offset: 0x00152E6C
		IBindableVectorView IBindableVector.GetView()
		{
			IBindableVector ibindableVectorNoThrow = this.GetIBindableVectorNoThrow();
			if (ibindableVectorNoThrow != null)
			{
				return ibindableVectorNoThrow.GetView();
			}
			return new ICustomPropertyProviderProxy<!0, !1>.IVectorViewToIBindableVectorViewAdapter<!0>(this.GetVectorOfT().GetView());
		}

		// Token: 0x0600646D RID: 25709 RVA: 0x00154C9C File Offset: 0x00152E9C
		bool IBindableVector.IndexOf(object value, out uint index)
		{
			IBindableVector ibindableVectorNoThrow = this.GetIBindableVectorNoThrow();
			if (ibindableVectorNoThrow != null)
			{
				return ibindableVectorNoThrow.IndexOf(value, out index);
			}
			return this.GetVectorOfT().IndexOf(ICustomPropertyProviderProxy<!0, !1>.ConvertTo<T1>(value), out index);
		}

		// Token: 0x0600646E RID: 25710 RVA: 0x00154CD0 File Offset: 0x00152ED0
		void IBindableVector.SetAt(uint index, object value)
		{
			IBindableVector ibindableVectorNoThrow = this.GetIBindableVectorNoThrow();
			if (ibindableVectorNoThrow != null)
			{
				ibindableVectorNoThrow.SetAt(index, value);
				return;
			}
			this.GetVectorOfT().SetAt(index, ICustomPropertyProviderProxy<!0, !1>.ConvertTo<T1>(value));
		}

		// Token: 0x0600646F RID: 25711 RVA: 0x00154D04 File Offset: 0x00152F04
		void IBindableVector.InsertAt(uint index, object value)
		{
			IBindableVector ibindableVectorNoThrow = this.GetIBindableVectorNoThrow();
			if (ibindableVectorNoThrow != null)
			{
				ibindableVectorNoThrow.InsertAt(index, value);
				return;
			}
			this.GetVectorOfT().InsertAt(index, ICustomPropertyProviderProxy<!0, !1>.ConvertTo<T1>(value));
		}

		// Token: 0x06006470 RID: 25712 RVA: 0x00154D38 File Offset: 0x00152F38
		void IBindableVector.RemoveAt(uint index)
		{
			IBindableVector ibindableVectorNoThrow = this.GetIBindableVectorNoThrow();
			if (ibindableVectorNoThrow != null)
			{
				ibindableVectorNoThrow.RemoveAt(index);
				return;
			}
			this.GetVectorOfT().RemoveAt(index);
		}

		// Token: 0x06006471 RID: 25713 RVA: 0x00154D64 File Offset: 0x00152F64
		void IBindableVector.Append(object value)
		{
			IBindableVector ibindableVectorNoThrow = this.GetIBindableVectorNoThrow();
			if (ibindableVectorNoThrow != null)
			{
				ibindableVectorNoThrow.Append(value);
				return;
			}
			this.GetVectorOfT().Append(ICustomPropertyProviderProxy<!0, !1>.ConvertTo<T1>(value));
		}

		// Token: 0x06006472 RID: 25714 RVA: 0x00154D94 File Offset: 0x00152F94
		void IBindableVector.RemoveAtEnd()
		{
			IBindableVector ibindableVectorNoThrow = this.GetIBindableVectorNoThrow();
			if (ibindableVectorNoThrow != null)
			{
				ibindableVectorNoThrow.RemoveAtEnd();
				return;
			}
			this.GetVectorOfT().RemoveAtEnd();
		}

		// Token: 0x06006473 RID: 25715 RVA: 0x00154DC0 File Offset: 0x00152FC0
		void IBindableVector.Clear()
		{
			IBindableVector ibindableVectorNoThrow = this.GetIBindableVectorNoThrow();
			if (ibindableVectorNoThrow != null)
			{
				ibindableVectorNoThrow.Clear();
				return;
			}
			this.GetVectorOfT().Clear();
		}

		// Token: 0x06006474 RID: 25716 RVA: 0x00154DE9 File Offset: 0x00152FE9
		[SecuritySafeCritical]
		private IBindableVector GetIBindableVectorNoThrow()
		{
			if ((this._flags & InterfaceForwardingSupport.IBindableVector) != InterfaceForwardingSupport.None)
			{
				return JitHelpers.UnsafeCast<IBindableVector>(this._target);
			}
			return null;
		}

		// Token: 0x06006475 RID: 25717 RVA: 0x00154E02 File Offset: 0x00153002
		[SecuritySafeCritical]
		private IVector_Raw<T1> GetVectorOfT()
		{
			if ((this._flags & InterfaceForwardingSupport.IVector) != InterfaceForwardingSupport.None)
			{
				return JitHelpers.UnsafeCast<IVector_Raw<T1>>(this._target);
			}
			throw new InvalidOperationException();
		}

		// Token: 0x06006476 RID: 25718 RVA: 0x00154E20 File Offset: 0x00153020
		object IBindableVectorView.GetAt(uint index)
		{
			IBindableVectorView ibindableVectorViewNoThrow = this.GetIBindableVectorViewNoThrow();
			if (ibindableVectorViewNoThrow != null)
			{
				return ibindableVectorViewNoThrow.GetAt(index);
			}
			return this.GetVectorViewOfT().GetAt(index);
		}

		// Token: 0x1700115B RID: 4443
		// (get) Token: 0x06006477 RID: 25719 RVA: 0x00154E50 File Offset: 0x00153050
		uint IBindableVectorView.Size
		{
			get
			{
				IBindableVectorView ibindableVectorViewNoThrow = this.GetIBindableVectorViewNoThrow();
				if (ibindableVectorViewNoThrow != null)
				{
					return ibindableVectorViewNoThrow.Size;
				}
				return this.GetVectorViewOfT().Size;
			}
		}

		// Token: 0x06006478 RID: 25720 RVA: 0x00154E7C File Offset: 0x0015307C
		bool IBindableVectorView.IndexOf(object value, out uint index)
		{
			IBindableVectorView ibindableVectorViewNoThrow = this.GetIBindableVectorViewNoThrow();
			if (ibindableVectorViewNoThrow != null)
			{
				return ibindableVectorViewNoThrow.IndexOf(value, out index);
			}
			return this.GetVectorViewOfT().IndexOf(ICustomPropertyProviderProxy<!0, !1>.ConvertTo<T2>(value), out index);
		}

		// Token: 0x06006479 RID: 25721 RVA: 0x00154EB0 File Offset: 0x001530B0
		IBindableIterator IBindableIterable.First()
		{
			IBindableVectorView ibindableVectorViewNoThrow = this.GetIBindableVectorViewNoThrow();
			if (ibindableVectorViewNoThrow != null)
			{
				return ibindableVectorViewNoThrow.First();
			}
			return new ICustomPropertyProviderProxy<!0, !1>.IteratorOfTToIteratorAdapter<!1>(this.GetVectorViewOfT().First());
		}

		// Token: 0x0600647A RID: 25722 RVA: 0x00154EDE File Offset: 0x001530DE
		[SecuritySafeCritical]
		private IBindableVectorView GetIBindableVectorViewNoThrow()
		{
			if ((this._flags & InterfaceForwardingSupport.IBindableVectorView) != InterfaceForwardingSupport.None)
			{
				return JitHelpers.UnsafeCast<IBindableVectorView>(this._target);
			}
			return null;
		}

		// Token: 0x0600647B RID: 25723 RVA: 0x00154EF7 File Offset: 0x001530F7
		[SecuritySafeCritical]
		private IVectorView<T2> GetVectorViewOfT()
		{
			if ((this._flags & InterfaceForwardingSupport.IVectorView) != InterfaceForwardingSupport.None)
			{
				return JitHelpers.UnsafeCast<IVectorView<T2>>(this._target);
			}
			throw new InvalidOperationException();
		}

		// Token: 0x0600647C RID: 25724 RVA: 0x00154F14 File Offset: 0x00153114
		private static T ConvertTo<T>(object value)
		{
			ThrowHelper.IfNullAndNullsAreIllegalThenThrow<T>(value, ExceptionArgument.value);
			return (!!0)((object)value);
		}

		// Token: 0x04002C86 RID: 11398
		private object _target;

		// Token: 0x04002C87 RID: 11399
		private InterfaceForwardingSupport _flags;

		// Token: 0x02000C70 RID: 3184
		private sealed class IVectorViewToIBindableVectorViewAdapter<T> : IBindableVectorView, IBindableIterable
		{
			// Token: 0x06007012 RID: 28690 RVA: 0x001812A3 File Offset: 0x0017F4A3
			public IVectorViewToIBindableVectorViewAdapter(IVectorView<T> vectorView)
			{
				this._vectorView = vectorView;
			}

			// Token: 0x06007013 RID: 28691 RVA: 0x001812B2 File Offset: 0x0017F4B2
			object IBindableVectorView.GetAt(uint index)
			{
				return this._vectorView.GetAt(index);
			}

			// Token: 0x17001351 RID: 4945
			// (get) Token: 0x06007014 RID: 28692 RVA: 0x001812C5 File Offset: 0x0017F4C5
			uint IBindableVectorView.Size
			{
				get
				{
					return this._vectorView.Size;
				}
			}

			// Token: 0x06007015 RID: 28693 RVA: 0x001812D2 File Offset: 0x0017F4D2
			bool IBindableVectorView.IndexOf(object value, out uint index)
			{
				return this._vectorView.IndexOf(ICustomPropertyProviderProxy<!0, !1>.ConvertTo<T>(value), out index);
			}

			// Token: 0x06007016 RID: 28694 RVA: 0x001812E6 File Offset: 0x0017F4E6
			IBindableIterator IBindableIterable.First()
			{
				return new ICustomPropertyProviderProxy<!0, !1>.IteratorOfTToIteratorAdapter<!2>(this._vectorView.First());
			}

			// Token: 0x04003794 RID: 14228
			private IVectorView<T> _vectorView;
		}

		// Token: 0x02000C71 RID: 3185
		private sealed class IteratorOfTToIteratorAdapter<T> : IBindableIterator
		{
			// Token: 0x06007017 RID: 28695 RVA: 0x001812F8 File Offset: 0x0017F4F8
			public IteratorOfTToIteratorAdapter(IIterator<T> iterator)
			{
				this._iterator = iterator;
			}

			// Token: 0x17001352 RID: 4946
			// (get) Token: 0x06007018 RID: 28696 RVA: 0x00181307 File Offset: 0x0017F507
			public bool HasCurrent
			{
				get
				{
					return this._iterator.HasCurrent;
				}
			}

			// Token: 0x17001353 RID: 4947
			// (get) Token: 0x06007019 RID: 28697 RVA: 0x00181314 File Offset: 0x0017F514
			public object Current
			{
				get
				{
					return this._iterator.Current;
				}
			}

			// Token: 0x0600701A RID: 28698 RVA: 0x00181326 File Offset: 0x0017F526
			public bool MoveNext()
			{
				return this._iterator.MoveNext();
			}

			// Token: 0x04003795 RID: 14229
			private IIterator<T> _iterator;
		}
	}
}
