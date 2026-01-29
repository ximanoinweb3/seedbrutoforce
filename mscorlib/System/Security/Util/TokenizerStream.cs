using System;

namespace System.Security.Util
{
	// Token: 0x0200035B RID: 859
	internal sealed class TokenizerStream
	{
		// Token: 0x06002BA7 RID: 11175 RVA: 0x000A446D File Offset: 0x000A266D
		internal TokenizerStream()
		{
			this.m_countTokens = 0;
			this.m_headTokens = new TokenizerShortBlock();
			this.m_headStrings = new TokenizerStringBlock();
			this.Reset();
		}

		// Token: 0x06002BA8 RID: 11176 RVA: 0x000A4498 File Offset: 0x000A2698
		internal void AddToken(short token)
		{
			if (this.m_currentTokens.m_block.Length <= this.m_indexTokens)
			{
				this.m_currentTokens.m_next = new TokenizerShortBlock();
				this.m_currentTokens = this.m_currentTokens.m_next;
				this.m_indexTokens = 0;
			}
			this.m_countTokens++;
			short[] block = this.m_currentTokens.m_block;
			int indexTokens = this.m_indexTokens;
			this.m_indexTokens = indexTokens + 1;
			block[indexTokens] = token;
		}

		// Token: 0x06002BA9 RID: 11177 RVA: 0x000A4510 File Offset: 0x000A2710
		internal void AddString(string str)
		{
			if (this.m_currentStrings.m_block.Length <= this.m_indexStrings)
			{
				this.m_currentStrings.m_next = new TokenizerStringBlock();
				this.m_currentStrings = this.m_currentStrings.m_next;
				this.m_indexStrings = 0;
			}
			string[] block = this.m_currentStrings.m_block;
			int indexStrings = this.m_indexStrings;
			this.m_indexStrings = indexStrings + 1;
			block[indexStrings] = str;
		}

		// Token: 0x06002BAA RID: 11178 RVA: 0x000A4578 File Offset: 0x000A2778
		internal void Reset()
		{
			this.m_lastTokens = null;
			this.m_currentTokens = this.m_headTokens;
			this.m_currentStrings = this.m_headStrings;
			this.m_indexTokens = 0;
			this.m_indexStrings = 0;
		}

		// Token: 0x06002BAB RID: 11179 RVA: 0x000A45A8 File Offset: 0x000A27A8
		internal short GetNextFullToken()
		{
			if (this.m_currentTokens.m_block.Length <= this.m_indexTokens)
			{
				this.m_lastTokens = this.m_currentTokens;
				this.m_currentTokens = this.m_currentTokens.m_next;
				this.m_indexTokens = 0;
			}
			short[] block = this.m_currentTokens.m_block;
			int indexTokens = this.m_indexTokens;
			this.m_indexTokens = indexTokens + 1;
			return block[indexTokens];
		}

		// Token: 0x06002BAC RID: 11180 RVA: 0x000A460C File Offset: 0x000A280C
		internal short GetNextToken()
		{
			return this.GetNextFullToken() & 255;
		}

		// Token: 0x06002BAD RID: 11181 RVA: 0x000A4628 File Offset: 0x000A2828
		internal string GetNextString()
		{
			if (this.m_currentStrings.m_block.Length <= this.m_indexStrings)
			{
				this.m_currentStrings = this.m_currentStrings.m_next;
				this.m_indexStrings = 0;
			}
			string[] block = this.m_currentStrings.m_block;
			int indexStrings = this.m_indexStrings;
			this.m_indexStrings = indexStrings + 1;
			return block[indexStrings];
		}

		// Token: 0x06002BAE RID: 11182 RVA: 0x000A467F File Offset: 0x000A287F
		internal void ThrowAwayNextString()
		{
			this.GetNextString();
		}

		// Token: 0x06002BAF RID: 11183 RVA: 0x000A4688 File Offset: 0x000A2888
		internal void TagLastToken(short tag)
		{
			if (this.m_indexTokens == 0)
			{
				this.m_lastTokens.m_block[this.m_lastTokens.m_block.Length - 1] = (short)((ushort)this.m_lastTokens.m_block[this.m_lastTokens.m_block.Length - 1] | (ushort)tag);
				return;
			}
			this.m_currentTokens.m_block[this.m_indexTokens - 1] = (short)((ushort)this.m_currentTokens.m_block[this.m_indexTokens - 1] | (ushort)tag);
		}

		// Token: 0x06002BB0 RID: 11184 RVA: 0x000A4706 File Offset: 0x000A2906
		internal int GetTokenCount()
		{
			return this.m_countTokens;
		}

		// Token: 0x06002BB1 RID: 11185 RVA: 0x000A4710 File Offset: 0x000A2910
		internal void GoToPosition(int position)
		{
			this.Reset();
			for (int i = 0; i < position; i++)
			{
				if (this.GetNextToken() == 3)
				{
					this.ThrowAwayNextString();
				}
			}
		}

		// Token: 0x04001166 RID: 4454
		private int m_countTokens;

		// Token: 0x04001167 RID: 4455
		private TokenizerShortBlock m_headTokens;

		// Token: 0x04001168 RID: 4456
		private TokenizerShortBlock m_lastTokens;

		// Token: 0x04001169 RID: 4457
		private TokenizerShortBlock m_currentTokens;

		// Token: 0x0400116A RID: 4458
		private int m_indexTokens;

		// Token: 0x0400116B RID: 4459
		private TokenizerStringBlock m_headStrings;

		// Token: 0x0400116C RID: 4460
		private TokenizerStringBlock m_currentStrings;

		// Token: 0x0400116D RID: 4461
		private int m_indexStrings;
	}
}
