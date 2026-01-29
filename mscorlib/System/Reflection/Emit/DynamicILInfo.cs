using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Reflection.Emit
{
	// Token: 0x02000606 RID: 1542
	[ComVisible(true)]
	public class DynamicILInfo
	{
		// Token: 0x060048E2 RID: 18658 RVA: 0x00107710 File Offset: 0x00105910
		internal DynamicILInfo(DynamicScope scope, DynamicMethod method, byte[] methodSignature)
		{
			this.m_method = method;
			this.m_scope = scope;
			this.m_methodSignature = this.m_scope.GetTokenFor(methodSignature);
			this.m_exceptions = EmptyArray<byte>.Value;
			this.m_code = EmptyArray<byte>.Value;
			this.m_localSignature = EmptyArray<byte>.Value;
		}

		// Token: 0x060048E3 RID: 18659 RVA: 0x00107764 File Offset: 0x00105964
		[SecurityCritical]
		internal void GetCallableMethod(RuntimeModule module, DynamicMethod dm)
		{
			dm.m_methodHandle = ModuleHandle.GetDynamicMethod(dm, module, this.m_method.Name, (byte[])this.m_scope[this.m_methodSignature], new DynamicResolver(this));
		}

		// Token: 0x17000B73 RID: 2931
		// (get) Token: 0x060048E4 RID: 18660 RVA: 0x0010779A File Offset: 0x0010599A
		internal byte[] LocalSignature
		{
			get
			{
				if (this.m_localSignature == null)
				{
					this.m_localSignature = SignatureHelper.GetLocalVarSigHelper().InternalGetSignatureArray();
				}
				return this.m_localSignature;
			}
		}

		// Token: 0x17000B74 RID: 2932
		// (get) Token: 0x060048E5 RID: 18661 RVA: 0x001077BA File Offset: 0x001059BA
		internal byte[] Exceptions
		{
			get
			{
				return this.m_exceptions;
			}
		}

		// Token: 0x17000B75 RID: 2933
		// (get) Token: 0x060048E6 RID: 18662 RVA: 0x001077C2 File Offset: 0x001059C2
		internal byte[] Code
		{
			get
			{
				return this.m_code;
			}
		}

		// Token: 0x17000B76 RID: 2934
		// (get) Token: 0x060048E7 RID: 18663 RVA: 0x001077CA File Offset: 0x001059CA
		internal int MaxStackSize
		{
			get
			{
				return this.m_maxStackSize;
			}
		}

		// Token: 0x17000B77 RID: 2935
		// (get) Token: 0x060048E8 RID: 18664 RVA: 0x001077D2 File Offset: 0x001059D2
		public DynamicMethod DynamicMethod
		{
			get
			{
				return this.m_method;
			}
		}

		// Token: 0x17000B78 RID: 2936
		// (get) Token: 0x060048E9 RID: 18665 RVA: 0x001077DA File Offset: 0x001059DA
		internal DynamicScope DynamicScope
		{
			get
			{
				return this.m_scope;
			}
		}

		// Token: 0x060048EA RID: 18666 RVA: 0x001077E2 File Offset: 0x001059E2
		public void SetCode(byte[] code, int maxStackSize)
		{
			this.m_code = ((code != null) ? ((byte[])code.Clone()) : EmptyArray<byte>.Value);
			this.m_maxStackSize = maxStackSize;
		}

		// Token: 0x060048EB RID: 18667 RVA: 0x00107808 File Offset: 0x00105A08
		[SecurityCritical]
		[CLSCompliant(false)]
		public unsafe void SetCode(byte* code, int codeSize, int maxStackSize)
		{
			if (codeSize < 0)
			{
				throw new ArgumentOutOfRangeException("codeSize", Environment.GetResourceString("ArgumentOutOfRange_GenericPositive"));
			}
			if (codeSize > 0 && code == null)
			{
				throw new ArgumentNullException("code");
			}
			this.m_code = new byte[codeSize];
			for (int i = 0; i < codeSize; i++)
			{
				this.m_code[i] = *code;
				code++;
			}
			this.m_maxStackSize = maxStackSize;
		}

		// Token: 0x060048EC RID: 18668 RVA: 0x00107870 File Offset: 0x00105A70
		public void SetExceptions(byte[] exceptions)
		{
			this.m_exceptions = ((exceptions != null) ? ((byte[])exceptions.Clone()) : EmptyArray<byte>.Value);
		}

		// Token: 0x060048ED RID: 18669 RVA: 0x00107890 File Offset: 0x00105A90
		[SecurityCritical]
		[CLSCompliant(false)]
		public unsafe void SetExceptions(byte* exceptions, int exceptionsSize)
		{
			if (exceptionsSize < 0)
			{
				throw new ArgumentOutOfRangeException("exceptionsSize", Environment.GetResourceString("ArgumentOutOfRange_GenericPositive"));
			}
			if (exceptionsSize > 0 && exceptions == null)
			{
				throw new ArgumentNullException("exceptions");
			}
			this.m_exceptions = new byte[exceptionsSize];
			for (int i = 0; i < exceptionsSize; i++)
			{
				this.m_exceptions[i] = *exceptions;
				exceptions++;
			}
		}

		// Token: 0x060048EE RID: 18670 RVA: 0x001078F1 File Offset: 0x00105AF1
		public void SetLocalSignature(byte[] localSignature)
		{
			this.m_localSignature = ((localSignature != null) ? ((byte[])localSignature.Clone()) : EmptyArray<byte>.Value);
		}

		// Token: 0x060048EF RID: 18671 RVA: 0x00107910 File Offset: 0x00105B10
		[SecurityCritical]
		[CLSCompliant(false)]
		public unsafe void SetLocalSignature(byte* localSignature, int signatureSize)
		{
			if (signatureSize < 0)
			{
				throw new ArgumentOutOfRangeException("signatureSize", Environment.GetResourceString("ArgumentOutOfRange_GenericPositive"));
			}
			if (signatureSize > 0 && localSignature == null)
			{
				throw new ArgumentNullException("localSignature");
			}
			this.m_localSignature = new byte[signatureSize];
			for (int i = 0; i < signatureSize; i++)
			{
				this.m_localSignature[i] = *localSignature;
				localSignature++;
			}
		}

		// Token: 0x060048F0 RID: 18672 RVA: 0x00107971 File Offset: 0x00105B71
		[SecuritySafeCritical]
		public int GetTokenFor(RuntimeMethodHandle method)
		{
			return this.DynamicScope.GetTokenFor(method);
		}

		// Token: 0x060048F1 RID: 18673 RVA: 0x0010797F File Offset: 0x00105B7F
		public int GetTokenFor(DynamicMethod method)
		{
			return this.DynamicScope.GetTokenFor(method);
		}

		// Token: 0x060048F2 RID: 18674 RVA: 0x0010798D File Offset: 0x00105B8D
		public int GetTokenFor(RuntimeMethodHandle method, RuntimeTypeHandle contextType)
		{
			return this.DynamicScope.GetTokenFor(method, contextType);
		}

		// Token: 0x060048F3 RID: 18675 RVA: 0x0010799C File Offset: 0x00105B9C
		public int GetTokenFor(RuntimeFieldHandle field)
		{
			return this.DynamicScope.GetTokenFor(field);
		}

		// Token: 0x060048F4 RID: 18676 RVA: 0x001079AA File Offset: 0x00105BAA
		public int GetTokenFor(RuntimeFieldHandle field, RuntimeTypeHandle contextType)
		{
			return this.DynamicScope.GetTokenFor(field, contextType);
		}

		// Token: 0x060048F5 RID: 18677 RVA: 0x001079B9 File Offset: 0x00105BB9
		public int GetTokenFor(RuntimeTypeHandle type)
		{
			return this.DynamicScope.GetTokenFor(type);
		}

		// Token: 0x060048F6 RID: 18678 RVA: 0x001079C7 File Offset: 0x00105BC7
		public int GetTokenFor(string literal)
		{
			return this.DynamicScope.GetTokenFor(literal);
		}

		// Token: 0x060048F7 RID: 18679 RVA: 0x001079D5 File Offset: 0x00105BD5
		public int GetTokenFor(byte[] signature)
		{
			return this.DynamicScope.GetTokenFor(signature);
		}

		// Token: 0x04001DD3 RID: 7635
		private DynamicMethod m_method;

		// Token: 0x04001DD4 RID: 7636
		private DynamicScope m_scope;

		// Token: 0x04001DD5 RID: 7637
		private byte[] m_exceptions;

		// Token: 0x04001DD6 RID: 7638
		private byte[] m_code;

		// Token: 0x04001DD7 RID: 7639
		private byte[] m_localSignature;

		// Token: 0x04001DD8 RID: 7640
		private int m_maxStackSize;

		// Token: 0x04001DD9 RID: 7641
		private int m_methodSignature;
	}
}
