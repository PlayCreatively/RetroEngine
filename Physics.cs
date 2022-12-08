using Microsoft.Xna.Framework;
using System;
using System.Linq;

namespace RetroEngine;

public static class Physics
{
	static Vector2 gravity;
	public static Vector2 Gravity
	{
		get => gravity; 
		set
		{
            gravity = value;
            GravityYSqrt = MathF.Sqrt(MathF.Abs(value.Y)) * MathF.Sign(value.Y);
        }
	}
	public static float GravityYSqrt { get; set; }

	public static bool CanCollide(this IMaskable maskable, int layerFlag)
	{
		return !maskable.HasMask || (maskable.Mask & layerFlag) != 0;
    }
    public static int GetMask(int layer) => LayerMask[layer];
    public static int SetMask(int layer, int mask) => LayerMask[layer] = mask;

	/// <summary>
	/// Gets a greedy mask for all of the flagged layers.
	/// </summary>
	/// <param name="layerFlag"></param>
	/// <returns></returns>
    public static int GetLayerFlagMask(int layerFlag)
	{
		int mask = 0;
		int i = 0;
		int layerFlagCheck = layerFlag;

		while (layerFlagCheck != 0)
		{
			//Console.WriteLine($"checking layer flag: {Convert.ToString(layerFlagCheck, 2)}");
			if((layerFlagCheck & 1) != 0)
			{
				//Console.WriteLine($"found flag: {i}. With mask: {Convert.ToString(LayerMask[i], 2)}");
				mask |= LayerMask[i];
			}

            layerFlagCheck = layerFlagCheck >> 1;
			i++;
		}

		//Console.WriteLine($"final mask: {Convert.ToString(mask, 2)}");
		return mask;
	}
    public static int [] LayerMask { get; set; } = Enumerable.Repeat(int.MaxValue, 16).ToArray();
}
