using System;
using System.Globalization;

namespace System.Reflection
{
	// Token: 0x020005CF RID: 1487
	[Serializable]
	internal struct MetadataToken
	{
		// Token: 0x06004554 RID: 17748 RVA: 0x000FDF32 File Offset: 0x000FC132
		public static implicit operator int(MetadataToken token)
		{
			return token.Value;
		}

		// Token: 0x06004555 RID: 17749 RVA: 0x000FDF3A File Offset: 0x000FC13A
		public static implicit operator MetadataToken(int token)
		{
			return new MetadataToken(token);
		}

		// Token: 0x06004556 RID: 17750 RVA: 0x000FDF44 File Offset: 0x000FC144
		public static bool IsTokenOfType(int token, params MetadataTokenType[] types)
		{
			for (int i = 0; i < types.Length; i++)
			{
				if ((MetadataTokenType)((long)token & (long)((ulong)-16777216)) == types[i])
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06004557 RID: 17751 RVA: 0x000FDF71 File Offset: 0x000FC171
		public static bool IsNullToken(int token)
		{
			return (token & 16777215) == 0;
		}

		// Token: 0x06004558 RID: 17752 RVA: 0x000FDF7D File Offset: 0x000FC17D
		public MetadataToken(int token)
		{
			this.Value = token;
		}

		// Token: 0x17000A89 RID: 2697
		// (get) Token: 0x06004559 RID: 17753 RVA: 0x000FDF86 File Offset: 0x000FC186
		public bool IsGlobalTypeDefToken
		{
			get
			{
				return this.Value == 33554433;
			}
		}

		// Token: 0x17000A8A RID: 2698
		// (get) Token: 0x0600455A RID: 17754 RVA: 0x000FDF95 File Offset: 0x000FC195
		public MetadataTokenType TokenType
		{
			get
			{
				return (MetadataTokenType)((long)this.Value & (long)((ulong)-16777216));
			}
		}

		// Token: 0x17000A8B RID: 2699
		// (get) Token: 0x0600455B RID: 17755 RVA: 0x000FDFA6 File Offset: 0x000FC1A6
		public bool IsTypeRef
		{
			get
			{
				return this.TokenType == MetadataTokenType.TypeRef;
			}
		}

		// Token: 0x17000A8C RID: 2700
		// (get) Token: 0x0600455C RID: 17756 RVA: 0x000FDFB5 File Offset: 0x000FC1B5
		public bool IsTypeDef
		{
			get
			{
				return this.TokenType == MetadataTokenType.TypeDef;
			}
		}

		// Token: 0x17000A8D RID: 2701
		// (get) Token: 0x0600455D RID: 17757 RVA: 0x000FDFC4 File Offset: 0x000FC1C4
		public bool IsFieldDef
		{
			get
			{
				return this.TokenType == MetadataTokenType.FieldDef;
			}
		}

		// Token: 0x17000A8E RID: 2702
		// (get) Token: 0x0600455E RID: 17758 RVA: 0x000FDFD3 File Offset: 0x000FC1D3
		public bool IsMethodDef
		{
			get
			{
				return this.TokenType == MetadataTokenType.MethodDef;
			}
		}

		// Token: 0x17000A8F RID: 2703
		// (get) Token: 0x0600455F RID: 17759 RVA: 0x000FDFE2 File Offset: 0x000FC1E2
		public bool IsMemberRef
		{
			get
			{
				return this.TokenType == MetadataTokenType.MemberRef;
			}
		}

		// Token: 0x17000A90 RID: 2704
		// (get) Token: 0x06004560 RID: 17760 RVA: 0x000FDFF1 File Offset: 0x000FC1F1
		public bool IsEvent
		{
			get
			{
				return this.TokenType == MetadataTokenType.Event;
			}
		}

		// Token: 0x17000A91 RID: 2705
		// (get) Token: 0x06004561 RID: 17761 RVA: 0x000FE000 File Offset: 0x000FC200
		public bool IsProperty
		{
			get
			{
				return this.TokenType == MetadataTokenType.Property;
			}
		}

		// Token: 0x17000A92 RID: 2706
		// (get) Token: 0x06004562 RID: 17762 RVA: 0x000FE00F File Offset: 0x000FC20F
		public bool IsParamDef
		{
			get
			{
				return this.TokenType == MetadataTokenType.ParamDef;
			}
		}

		// Token: 0x17000A93 RID: 2707
		// (get) Token: 0x06004563 RID: 17763 RVA: 0x000FE01E File Offset: 0x000FC21E
		public bool IsTypeSpec
		{
			get
			{
				return this.TokenType == MetadataTokenType.TypeSpec;
			}
		}

		// Token: 0x17000A94 RID: 2708
		// (get) Token: 0x06004564 RID: 17764 RVA: 0x000FE02D File Offset: 0x000FC22D
		public bool IsMethodSpec
		{
			get
			{
				return this.TokenType == MetadataTokenType.MethodSpec;
			}
		}

		// Token: 0x17000A95 RID: 2709
		// (get) Token: 0x06004565 RID: 17765 RVA: 0x000FE03C File Offset: 0x000FC23C
		public bool IsString
		{
			get
			{
				return this.TokenType == MetadataTokenType.String;
			}
		}

		// Token: 0x17000A96 RID: 2710
		// (get) Token: 0x06004566 RID: 17766 RVA: 0x000FE04B File Offset: 0x000FC24B
		public bool IsSignature
		{
			get
			{
				return this.TokenType == MetadataTokenType.Signature;
			}
		}

		// Token: 0x17000A97 RID: 2711
		// (get) Token: 0x06004567 RID: 17767 RVA: 0x000FE05A File Offset: 0x000FC25A
		public bool IsModule
		{
			get
			{
				return this.TokenType == MetadataTokenType.Module;
			}
		}

		// Token: 0x17000A98 RID: 2712
		// (get) Token: 0x06004568 RID: 17768 RVA: 0x000FE065 File Offset: 0x000FC265
		public bool IsAssembly
		{
			get
			{
				return this.TokenType == MetadataTokenType.Assembly;
			}
		}

		// Token: 0x17000A99 RID: 2713
		// (get) Token: 0x06004569 RID: 17769 RVA: 0x000FE074 File Offset: 0x000FC274
		public bool IsGenericPar
		{
			get
			{
				return this.TokenType == MetadataTokenType.GenericPar;
			}
		}

		// Token: 0x0600456A RID: 17770 RVA: 0x000FE083 File Offset: 0x000FC283
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "0x{0:x8}", this.Value);
		}

		// Token: 0x04001C94 RID: 7316
		public int Value;
	}
}
