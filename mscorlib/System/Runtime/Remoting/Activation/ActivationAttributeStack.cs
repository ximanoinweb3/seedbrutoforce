using System;

namespace System.Runtime.Remoting.Activation
{
	// Token: 0x0200086B RID: 2155
	internal class ActivationAttributeStack
	{
		// Token: 0x06005BFC RID: 23548 RVA: 0x00141F2F File Offset: 0x0014012F
		internal ActivationAttributeStack()
		{
			this.activationTypes = new object[4];
			this.activationAttributes = new object[4];
			this.freeIndex = 0;
		}

		// Token: 0x06005BFD RID: 23549 RVA: 0x00141F58 File Offset: 0x00140158
		internal void Push(Type typ, object[] attr)
		{
			if (this.freeIndex == this.activationTypes.Length)
			{
				object[] destinationArray = new object[this.activationTypes.Length * 2];
				object[] destinationArray2 = new object[this.activationAttributes.Length * 2];
				Array.Copy(this.activationTypes, destinationArray, this.activationTypes.Length);
				Array.Copy(this.activationAttributes, destinationArray2, this.activationAttributes.Length);
				this.activationTypes = destinationArray;
				this.activationAttributes = destinationArray2;
			}
			this.activationTypes[this.freeIndex] = typ;
			this.activationAttributes[this.freeIndex] = attr;
			this.freeIndex++;
		}

		// Token: 0x06005BFE RID: 23550 RVA: 0x00141FF5 File Offset: 0x001401F5
		internal object[] Peek(Type typ)
		{
			if (this.freeIndex == 0 || this.activationTypes[this.freeIndex - 1] != typ)
			{
				return null;
			}
			return (object[])this.activationAttributes[this.freeIndex - 1];
		}

		// Token: 0x06005BFF RID: 23551 RVA: 0x00142028 File Offset: 0x00140228
		internal void Pop(Type typ)
		{
			if (this.freeIndex != 0 && this.activationTypes[this.freeIndex - 1] == typ)
			{
				this.freeIndex--;
				this.activationTypes[this.freeIndex] = null;
				this.activationAttributes[this.freeIndex] = null;
			}
		}

		// Token: 0x04002937 RID: 10551
		private object[] activationTypes;

		// Token: 0x04002938 RID: 10552
		private object[] activationAttributes;

		// Token: 0x04002939 RID: 10553
		private int freeIndex;
	}
}
