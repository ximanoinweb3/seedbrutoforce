using System;
using System.Runtime.CompilerServices;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020009D4 RID: 2516
	internal sealed class CLRIReferenceImpl<T> : CLRIPropertyValueImpl, IReference<!0>, IPropertyValue, ICustomPropertyProvider
	{
		// Token: 0x06006407 RID: 25607 RVA: 0x0015416C File Offset: 0x0015236C
		public CLRIReferenceImpl(PropertyType type, T obj) : base(type, obj)
		{
			this._value = obj;
		}

		// Token: 0x1700114A RID: 4426
		// (get) Token: 0x06006408 RID: 25608 RVA: 0x00154182 File Offset: 0x00152382
		public T Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x06006409 RID: 25609 RVA: 0x0015418A File Offset: 0x0015238A
		public override string ToString()
		{
			if (this._value != null)
			{
				return this._value.ToString();
			}
			return base.ToString();
		}

		// Token: 0x0600640A RID: 25610 RVA: 0x001541B1 File Offset: 0x001523B1
		ICustomProperty ICustomPropertyProvider.GetCustomProperty(string name)
		{
			return ICustomPropertyProviderImpl.CreateProperty(this._value, name);
		}

		// Token: 0x0600640B RID: 25611 RVA: 0x001541C4 File Offset: 0x001523C4
		ICustomProperty ICustomPropertyProvider.GetIndexedProperty(string name, Type indexParameterType)
		{
			return ICustomPropertyProviderImpl.CreateIndexedProperty(this._value, name, indexParameterType);
		}

		// Token: 0x0600640C RID: 25612 RVA: 0x001541D8 File Offset: 0x001523D8
		string ICustomPropertyProvider.GetStringRepresentation()
		{
			return this._value.ToString();
		}

		// Token: 0x1700114B RID: 4427
		// (get) Token: 0x0600640D RID: 25613 RVA: 0x001541EA File Offset: 0x001523EA
		Type ICustomPropertyProvider.Type
		{
			get
			{
				return this._value.GetType();
			}
		}

		// Token: 0x0600640E RID: 25614 RVA: 0x001541FC File Offset: 0x001523FC
		[FriendAccessAllowed]
		internal static object UnboxHelper(object wrapper)
		{
			IReference<T> reference = (IReference<!0>)wrapper;
			return reference.Value;
		}

		// Token: 0x04002C79 RID: 11385
		private T _value;
	}
}
