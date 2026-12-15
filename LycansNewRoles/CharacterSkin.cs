using System.Collections.Generic;
using UnityEngine;

namespace LycansNewRoles;

public class CharacterSkin
{
	public GameObject Metarig;

	public GameObject SkinMeshRenderer;

	public Shader DefaultShader;

	public Avatar Avatar;

	public bool IsOriginalSkin;

	public List<Texture> SkinTextures = new List<Texture>();

	public Texture SkinPetrified;

	public Texture SkinZombified;

	public Texture SkinPoisoned;

	public List<Texture> TopTextures = new List<Texture>();

	public void LoadTextures(AssetBundle skinsBundle, string assetTexturePrefix)
	{
		SkinPetrified = GetTexture(skinsBundle, assetTexturePrefix + "_petrified");
		SkinZombified = GetTexture(skinsBundle, assetTexturePrefix + "_zombie");
		SkinPoisoned = GetTexture(skinsBundle, assetTexturePrefix + "_poison");
		TopTextures.Add(GetTexture(skinsBundle, assetTexturePrefix + "_blue"));
		TopTextures.Add(GetTexture(skinsBundle, assetTexturePrefix + "_green"));
		TopTextures.Add(GetTexture(skinsBundle, assetTexturePrefix + "_yellow"));
		TopTextures.Add(GetTexture(skinsBundle, assetTexturePrefix + "_red"));
		TopTextures.Add(GetTexture(skinsBundle, assetTexturePrefix + "_cyan"));
		TopTextures.Add(GetTexture(skinsBundle, assetTexturePrefix + "_pink"));
		TopTextures.Add(GetTexture(skinsBundle, assetTexturePrefix + "_orange"));
		TopTextures.Add(GetTexture(skinsBundle, assetTexturePrefix + "_gray"));
		TopTextures.Add(GetTexture(skinsBundle, assetTexturePrefix + "_purple"));
		TopTextures.Add(GetTexture(skinsBundle, assetTexturePrefix + "_brown"));
		TopTextures.Add(GetTexture(skinsBundle, assetTexturePrefix + "_lemon"));
		TopTextures.Add(GetTexture(skinsBundle, assetTexturePrefix + "_darkblue"));
	}

	private Texture GetTexture(AssetBundle skinsBundle, string textureWithoutSuffix)
	{
		Texture val = skinsBundle.LoadAsset<Texture>(textureWithoutSuffix + ".jpg");
		if ((Object)(object)val == (Object)null)
		{
			val = skinsBundle.LoadAsset<Texture>(textureWithoutSuffix + ".png");
		}
		if ((Object)(object)val == (Object)null)
		{
			Plugin.Logger.LogInfo((object)("Could not find character texture: " + textureWithoutSuffix));
		}
		return val;
	}
}
