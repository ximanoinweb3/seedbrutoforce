using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security;

namespace System.Reflection.Emit
{
	// Token: 0x02000607 RID: 1543
	internal class DynamicScope
	{
		// Token: 0x060048F8 RID: 18680 RVA: 0x001079E3 File Offset: 0x00105BE3
		internal DynamicScope()
		{
			this.m_tokens = new List<object>();
			this.m_tokens.Add(null);
		}

		// Token: 0x17000B79 RID: 2937
		internal object this[int token]
		{
			get
			{
				token &= 16777215;
				if (token < 0 || token > this.m_tokens.Count)
				{
					return null;
				}
				return this.m_tokens[token];
			}
		}

		// Token: 0x060048FA RID: 18682 RVA: 0x00107A2D File Offset: 0x00105C2D
		internal int GetTokenFor(VarArgMethod varArgMethod)
		{
			this.m_tokens.Add(varArgMethod);
			return this.m_tokens.Count - 1 | 167772160;
		}

		// Token: 0x060048FB RID: 18683 RVA: 0x00107A4E File Offset: 0x00105C4E
		internal string GetString(int token)
		{
			return this[token] as string;
		}

		// Token: 0x060048FC RID: 18684 RVA: 0x00107A5C File Offset: 0x00105C5C
		internal byte[] ResolveSignature(int token, int fromMethod)
		{
			if (fromMethod == 0)
			{
				return (byte[])this[token];
			}
			VarArgMethod varArgMethod = this[token] as VarArgMethod;
			if (varArgMethod == null)
			{
				return null;
			}
			return varArgMethod.m_signature.GetSignature(true);
		}

		// Token: 0x060048FD RID: 18685 RVA: 0x00107A98 File Offset: 0x00105C98
		[SecuritySafeCritical]
		public int GetTokenFor(RuntimeMethodHandle method)
		{
			IRuntimeMethodInfo methodInfo = method.GetMethodInfo();
			RuntimeMethodHandleInternal value = methodInfo.Value;
			if (methodInfo != null && !RuntimeMethodHandle.IsDynamicMethod(value))
			{
				RuntimeType declaringType = RuntimeMethodHandle.GetDeclaringType(value);
				if (declaringType != null && RuntimeTypeHandle.HasInstantiation(declaringType))
				{
					MethodBase methodBase = RuntimeType.GetMethodBase(methodInfo);
					Type genericTypeDefinition = methodBase.DeclaringType.GetGenericTypeDefinition();
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Argument_MethodDeclaringTypeGenericLcg"), methodBase, genericTypeDefinition));
				}
			}
			this.m_tokens.Add(method);
			return this.m_tokens.Count - 1 | 100663296;
		}

		// Token: 0x060048FE RID: 18686 RVA: 0x00107B2C File Offset: 0x00105D2C
		public int GetTokenFor(RuntimeMethodHandle method, RuntimeTypeHandle typeContext)
		{
			this.m_tokens.Add(new GenericMethodInfo(method, typeContext));
			return this.m_tokens.Count - 1 | 100663296;
		}

		// Token: 0x060048FF RID: 18687 RVA: 0x00107B53 File Offset: 0x00105D53
		public int GetTokenFor(DynamicMethod method)
		{
			this.m_tokens.Add(method);
			return this.m_tokens.Count - 1 | 100663296;
		}

		// Token: 0x06004900 RID: 18688 RVA: 0x00107B74 File Offset: 0x00105D74
		public int GetTokenFor(RuntimeFieldHandle field)
		{
			this.m_tokens.Add(field);
			return this.m_tokens.Count - 1 | 67108864;
		}

		// Token: 0x06004901 RID: 18689 RVA: 0x00107B9A File Offset: 0x00105D9A
		public int GetTokenFor(RuntimeFieldHandle field, RuntimeTypeHandle typeContext)
		{
			this.m_tokens.Add(new GenericFieldInfo(field, typeContext));
			return this.m_tokens.Count - 1 | 67108864;
		}

		// Token: 0x06004902 RID: 18690 RVA: 0x00107BC1 File Offset: 0x00105DC1
		public int GetTokenFor(RuntimeTypeHandle type)
		{
			this.m_tokens.Add(type);
			return this.m_tokens.Count - 1 | 33554432;
		}

		// Token: 0x06004903 RID: 18691 RVA: 0x00107BE7 File Offset: 0x00105DE7
		public int GetTokenFor(string literal)
		{
			this.m_tokens.Add(literal);
			return this.m_tokens.Count - 1 | 1879048192;
		}

		// Token: 0x06004904 RID: 18692 RVA: 0x00107C08 File Offset: 0x00105E08
		public int GetTokenFor(byte[] signature)
		{
			this.m_tokens.Add(signature);
			return this.m_tokens.Count - 1 | 285212672;
		}

		// Token: 0x04001DDA RID: 7642
		internal List<object> m_tokens;
	}
}
