using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	// Token: 0x02000618 RID: 1560
	[ClassInterface(ClassInterfaceType.None)]
	[ComDefaultInterface(typeof(_LocalBuilder))]
	[ComVisible(true)]
	public sealed class LocalBuilder : LocalVariableInfo, _LocalBuilder
	{
		// Token: 0x060049E4 RID: 18916 RVA: 0x0010B3BF File Offset: 0x001095BF
		private LocalBuilder()
		{
		}

		// Token: 0x060049E5 RID: 18917 RVA: 0x0010B3C7 File Offset: 0x001095C7
		internal LocalBuilder(int localIndex, Type localType, MethodInfo methodBuilder) : this(localIndex, localType, methodBuilder, false)
		{
		}

		// Token: 0x060049E6 RID: 18918 RVA: 0x0010B3D3 File Offset: 0x001095D3
		internal LocalBuilder(int localIndex, Type localType, MethodInfo methodBuilder, bool isPinned)
		{
			this.m_isPinned = isPinned;
			this.m_localIndex = localIndex;
			this.m_localType = localType;
			this.m_methodBuilder = methodBuilder;
		}

		// Token: 0x060049E7 RID: 18919 RVA: 0x0010B3F8 File Offset: 0x001095F8
		internal int GetLocalIndex()
		{
			return this.m_localIndex;
		}

		// Token: 0x060049E8 RID: 18920 RVA: 0x0010B400 File Offset: 0x00109600
		internal MethodInfo GetMethodBuilder()
		{
			return this.m_methodBuilder;
		}

		// Token: 0x17000B96 RID: 2966
		// (get) Token: 0x060049E9 RID: 18921 RVA: 0x0010B408 File Offset: 0x00109608
		public override bool IsPinned
		{
			get
			{
				return this.m_isPinned;
			}
		}

		// Token: 0x17000B97 RID: 2967
		// (get) Token: 0x060049EA RID: 18922 RVA: 0x0010B410 File Offset: 0x00109610
		public override Type LocalType
		{
			get
			{
				return this.m_localType;
			}
		}

		// Token: 0x17000B98 RID: 2968
		// (get) Token: 0x060049EB RID: 18923 RVA: 0x0010B418 File Offset: 0x00109618
		public override int LocalIndex
		{
			get
			{
				return this.m_localIndex;
			}
		}

		// Token: 0x060049EC RID: 18924 RVA: 0x0010B420 File Offset: 0x00109620
		public void SetLocalSymInfo(string name)
		{
			this.SetLocalSymInfo(name, 0, 0);
		}

		// Token: 0x060049ED RID: 18925 RVA: 0x0010B42C File Offset: 0x0010962C
		public void SetLocalSymInfo(string name, int startOffset, int endOffset)
		{
			MethodBuilder methodBuilder = this.m_methodBuilder as MethodBuilder;
			if (methodBuilder == null)
			{
				throw new NotSupportedException();
			}
			ModuleBuilder moduleBuilder = (ModuleBuilder)methodBuilder.Module;
			if (methodBuilder.IsTypeCreated())
			{
				throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_TypeHasBeenCreated"));
			}
			if (moduleBuilder.GetSymWriter() == null)
			{
				throw new InvalidOperationException(Environment.GetResourceString("InvalidOperation_NotADebugModule"));
			}
			SignatureHelper fieldSigHelper = SignatureHelper.GetFieldSigHelper(moduleBuilder);
			fieldSigHelper.AddArgument(this.m_localType);
			int num;
			byte[] sourceArray = fieldSigHelper.InternalGetSignature(out num);
			byte[] array = new byte[num - 1];
			Array.Copy(sourceArray, 1, array, 0, num - 1);
			int currentActiveScopeIndex = methodBuilder.GetILGenerator().m_ScopeTree.GetCurrentActiveScopeIndex();
			if (currentActiveScopeIndex == -1)
			{
				methodBuilder.m_localSymInfo.AddLocalSymInfo(name, array, this.m_localIndex, startOffset, endOffset);
				return;
			}
			methodBuilder.GetILGenerator().m_ScopeTree.AddLocalSymInfoToCurrentScope(name, array, this.m_localIndex, startOffset, endOffset);
		}

		// Token: 0x060049EE RID: 18926 RVA: 0x0010B513 File Offset: 0x00109713
		void _LocalBuilder.GetTypeInfoCount(out uint pcTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060049EF RID: 18927 RVA: 0x0010B51A File Offset: 0x0010971A
		void _LocalBuilder.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060049F0 RID: 18928 RVA: 0x0010B521 File Offset: 0x00109721
		void _LocalBuilder.GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060049F1 RID: 18929 RVA: 0x0010B528 File Offset: 0x00109728
		void _LocalBuilder.Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr)
		{
			throw new NotImplementedException();
		}

		// Token: 0x04001E4B RID: 7755
		private int m_localIndex;

		// Token: 0x04001E4C RID: 7756
		private Type m_localType;

		// Token: 0x04001E4D RID: 7757
		private MethodInfo m_methodBuilder;

		// Token: 0x04001E4E RID: 7758
		private bool m_isPinned;
	}
}
