using System;
using System.Security;

namespace System.Runtime.Remoting
{
	// Token: 0x0200078B RID: 1931
	[Serializable]
	internal class TypeInfo : IRemotingTypeInfo
	{
		// Token: 0x17000E01 RID: 3585
		// (get) Token: 0x06005463 RID: 21603 RVA: 0x0012B31C File Offset: 0x0012951C
		// (set) Token: 0x06005464 RID: 21604 RVA: 0x0012B324 File Offset: 0x00129524
		public virtual string TypeName
		{
			[SecurityCritical]
			get
			{
				return this.serverType;
			}
			[SecurityCritical]
			set
			{
				this.serverType = value;
			}
		}

		// Token: 0x06005465 RID: 21605 RVA: 0x0012B330 File Offset: 0x00129530
		[SecurityCritical]
		public virtual bool CanCastTo(Type castType, object o)
		{
			if (null != castType)
			{
				if (castType == typeof(MarshalByRefObject) || castType == typeof(object))
				{
					return true;
				}
				if (castType.IsInterface)
				{
					return this.interfacesImplemented != null && this.CanCastTo(castType, this.InterfacesImplemented);
				}
				if (castType.IsMarshalByRef)
				{
					if (this.CompareTypes(castType, this.serverType))
					{
						return true;
					}
					if (this.serverHierarchy != null && this.CanCastTo(castType, this.ServerHierarchy))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06005466 RID: 21606 RVA: 0x0012B3BF File Offset: 0x001295BF
		[SecurityCritical]
		internal static string GetQualifiedTypeName(RuntimeType type)
		{
			if (type == null)
			{
				return null;
			}
			return RemotingServices.GetDefaultQualifiedTypeName(type);
		}

		// Token: 0x06005467 RID: 21607 RVA: 0x0012B3D4 File Offset: 0x001295D4
		internal static bool ParseTypeAndAssembly(string typeAndAssembly, out string typeName, out string assemName)
		{
			if (typeAndAssembly == null)
			{
				typeName = null;
				assemName = null;
				return false;
			}
			int num = typeAndAssembly.IndexOf(',');
			if (num == -1)
			{
				typeName = typeAndAssembly;
				assemName = null;
				return true;
			}
			typeName = typeAndAssembly.Substring(0, num);
			assemName = typeAndAssembly.Substring(num + 1).Trim();
			return true;
		}

		// Token: 0x06005468 RID: 21608 RVA: 0x0012B41C File Offset: 0x0012961C
		[SecurityCritical]
		internal TypeInfo(RuntimeType typeOfObj)
		{
			this.ServerType = TypeInfo.GetQualifiedTypeName(typeOfObj);
			RuntimeType runtimeType = (RuntimeType)typeOfObj.BaseType;
			int num = 0;
			while (runtimeType != typeof(MarshalByRefObject) && runtimeType != null)
			{
				runtimeType = (RuntimeType)runtimeType.BaseType;
				num++;
			}
			string[] array = null;
			if (num > 0)
			{
				array = new string[num];
				runtimeType = (RuntimeType)typeOfObj.BaseType;
				for (int i = 0; i < num; i++)
				{
					array[i] = TypeInfo.GetQualifiedTypeName(runtimeType);
					runtimeType = (RuntimeType)runtimeType.BaseType;
				}
			}
			this.ServerHierarchy = array;
			Type[] interfaces = typeOfObj.GetInterfaces();
			string[] array2 = null;
			bool isInterface = typeOfObj.IsInterface;
			if (interfaces.Length != 0 || isInterface)
			{
				array2 = new string[interfaces.Length + (isInterface ? 1 : 0)];
				for (int j = 0; j < interfaces.Length; j++)
				{
					array2[j] = TypeInfo.GetQualifiedTypeName((RuntimeType)interfaces[j]);
				}
				if (isInterface)
				{
					array2[array2.Length - 1] = TypeInfo.GetQualifiedTypeName(typeOfObj);
				}
			}
			this.InterfacesImplemented = array2;
		}

		// Token: 0x17000E02 RID: 3586
		// (get) Token: 0x06005469 RID: 21609 RVA: 0x0012B52B File Offset: 0x0012972B
		// (set) Token: 0x0600546A RID: 21610 RVA: 0x0012B533 File Offset: 0x00129733
		internal string ServerType
		{
			get
			{
				return this.serverType;
			}
			set
			{
				this.serverType = value;
			}
		}

		// Token: 0x17000E03 RID: 3587
		// (get) Token: 0x0600546B RID: 21611 RVA: 0x0012B53C File Offset: 0x0012973C
		// (set) Token: 0x0600546C RID: 21612 RVA: 0x0012B544 File Offset: 0x00129744
		private string[] ServerHierarchy
		{
			get
			{
				return this.serverHierarchy;
			}
			set
			{
				this.serverHierarchy = value;
			}
		}

		// Token: 0x17000E04 RID: 3588
		// (get) Token: 0x0600546D RID: 21613 RVA: 0x0012B54D File Offset: 0x0012974D
		// (set) Token: 0x0600546E RID: 21614 RVA: 0x0012B555 File Offset: 0x00129755
		private string[] InterfacesImplemented
		{
			get
			{
				return this.interfacesImplemented;
			}
			set
			{
				this.interfacesImplemented = value;
			}
		}

		// Token: 0x0600546F RID: 21615 RVA: 0x0012B560 File Offset: 0x00129760
		[SecurityCritical]
		private bool CompareTypes(Type type1, string type2)
		{
			Type right = RemotingServices.InternalGetTypeFromQualifiedTypeName(type2);
			return type1 == right;
		}

		// Token: 0x06005470 RID: 21616 RVA: 0x0012B57C File Offset: 0x0012977C
		[SecurityCritical]
		private bool CanCastTo(Type castType, string[] types)
		{
			bool result = false;
			if (null != castType)
			{
				for (int i = 0; i < types.Length; i++)
				{
					if (this.CompareTypes(castType, types[i]))
					{
						result = true;
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x040026AA RID: 9898
		private string serverType;

		// Token: 0x040026AB RID: 9899
		private string[] serverHierarchy;

		// Token: 0x040026AC RID: 9900
		private string[] interfacesImplemented;
	}
}
