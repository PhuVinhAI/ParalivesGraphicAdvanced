using UnityEngine;

public static class Texture2DExtensions
{
	public static Texture2D Scale(Texture2D self, float scaleX, float scaleY)
	{
		int num = (int)((float)self.width * scaleX);
		int num2 = (int)((float)self.height * scaleY);
		Texture2D texture2D = new Texture2D(num, num2);
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < num2; j++)
			{
				float num3 = (float)i / (float)num * (float)(self.width - 1);
				float num4 = (float)j / (float)num2 * (float)(self.height - 1);
				int num5 = (int)num3;
				int num6 = (int)num4;
				Color pixel = self.GetPixel(num5, num6);
				Color pixel2 = self.GetPixel(num5 + 1, num6);
				Color pixel3 = self.GetPixel(num5, num6 + 1);
				Color pixel4 = self.GetPixel(num5 + 1, num6 + 1);
				float r = Blerp(pixel.r, pixel2.r, pixel3.r, pixel4.r, num3 - (float)num5, num4 - (float)num6);
				float g = Blerp(pixel.g, pixel2.g, pixel3.g, pixel4.g, num3 - (float)num5, num4 - (float)num6);
				float b = Blerp(pixel.b, pixel2.b, pixel3.b, pixel4.b, num3 - (float)num5, num4 - (float)num6);
				float a = Blerp(pixel.a, pixel2.a, pixel3.a, pixel4.a, num3 - (float)num5, num4 - (float)num6);
				Color color = new Color(r, g, b, a);
				texture2D.SetPixel(i, j, color);
			}
		}
		texture2D.Apply();
		return texture2D;
		static float Blerp(float c00, float c10, float c01, float c11, float tx, float ty)
		{
			return Lerp(Lerp(c00, c10, tx), Lerp(c01, c11, tx), ty);
		}
		static float Lerp(float s, float e, float t)
		{
			return s + (e - s) * t;
		}
	}
}
